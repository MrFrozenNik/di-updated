import {useForm} from "react-hook-form";
import type {FieldPathByValue} from "react-hook-form";
import {useEffect, useState} from "react";

const API_URL = "http://localhost:5001";

interface FormValues {
    file: FileList;
    filters: string[] | string | false;
    width?: number;
    height?: number;
    colors: string;
    font: string;
    baseFontSize: number;
    weightStep: number;
    wordPadding: number;
    cellSize: number;
    searchStepPixels: number;
    turnSpacingDivisor: number;
}

interface FilterInfo {
    id: string;
    name: string;
}

const readServerError = async (response: Response): Promise<string> => {
    const text = await response.text();
    try {
        const problem = JSON.parse(text);
        if (problem.errors) {
            return (Object.values(problem.errors) as string[][]).flat().join("\n");
        }
        return problem.title ?? text;
    } catch {
        return text || `Ошибка сервера: ${response.status}`;
    }
};

export default function App() {
    const {register, handleSubmit, formState: {errors, isSubmitting}} = useForm<FormValues>({
        defaultValues: {
            filters: [],
            colors: "#003153 #6A5ACD #42AAFF",
            font: "Arial",
            baseFontSize: 14,
            weightStep: 8,
            wordPadding: 2,
            cellSize: 5,
            searchStepPixels: 1,
            turnSpacingDivisor: 2,
        }
    });

    const [error, setError] = useState<string | null>(null);
    const [filters, setFilters] = useState<FilterInfo[]>([]);

    const handleError = (e: unknown) => {
        setError(e instanceof Error ? e.message : "Неизвестная ошибка");
    };

    useEffect(() => {
        let cancelled = false;

        const load = async () => {
            try {
                const res = await fetch(`${API_URL}/filters`);
                if (!res.ok) {
                    if (!cancelled) setError("Не удалось загрузить фильтры");
                    return;
                }
                const data: FilterInfo[] = await res.json();
                if (!cancelled) setFilters(data);
            } catch (e) {
                if (!cancelled) handleError(e);
            }
        };

        void load();
        return () => {
            cancelled = true;
        };
    }, []);

    const onSubmit = async (data: FormValues) => {
        setError(null);

        const formData = new FormData();
        formData.append("File", data.file[0]);

        const selectedFilters = Array.isArray(data.filters)
            ? data.filters
            : data.filters ? [data.filters] : [];
        selectedFilters.forEach(f => formData.append("Filters", f));

        data.colors.split(/[\s,]+/).filter(Boolean).forEach(color => formData.append("Colors", color));

        if (data.width && data.height) {
            formData.append("Width", String(data.width));
            formData.append("Height", String(data.height));
        }

        formData.append("Font", data.font);
        formData.append("BaseFontSize", String(data.baseFontSize));
        formData.append("WeightStep", String(data.weightStep));
        formData.append("WordPadding", String(data.wordPadding));

        formData.append("AlgSettings[0].CellSize", String(data.cellSize));
        formData.append("AlgSettings[0].SearchStepPixels", String(data.searchStepPixels));
        formData.append("AlgSettings[0].TurnSpacingDivisor", String(data.turnSpacingDivisor));

        try {
            const response = await fetch(`${API_URL}/tagcloud/generate`, {
                method: "POST",
                body: formData,
            });

            if (!response.ok) {
                setError(await readServerError(response));
                return;
            }

            const blob = await response.blob();
            const url = URL.createObjectURL(blob);
            const link = document.createElement("a");
            link.href = url;
            link.download = "tagclouds.zip";
            document.body.appendChild(link);
            link.click();
            link.remove();
            setTimeout(() => URL.revokeObjectURL(url), 1000);
        } catch (e) {
            handleError(e);
        }
    };

    const numericField = (
        field: FieldPathByValue<FormValues, number | undefined>,
        label: string,
        options: { required?: boolean; step?: string; min?: number } = {}
    ) => (
        <div className="mb-2">
            <label className="form-label" htmlFor={field}>{label}</label>
            <input
                id={field}
                type="number"
                className="form-control"
                min={options.min ?? 1}
                step={options.step}
                required={options.required}
                {...register(field, {valueAsNumber: true})}
            />
        </div>
    );

    return (
        <div className="container my-4">
            <h1>Облако тегов</h1>

            <form onSubmit={handleSubmit(onSubmit)}>
                <input
                    id="file"
                    type="file"
                    accept=".doc,.docx,.txt"
                    className={`form-control ${errors.file ? "is-invalid" : ""}`}
                    aria-describedby="fileHelp"
                    {...register("file", {
                        validate: files => (files && files.length > 0) || "Выберите файл",
                    })}
                />
                {errors.file && <div className="invalid-feedback">{errors.file.message}</div>}
                <div id="fileHelp" className="form-text">
                    Допустимые расширения: .doc, .docx, .txt
                </div>

                <h4 className="mt-3">Фильтры</h4>
                {filters.map(filter => (
                    <div className="form-check" key={filter.id}>
                        <input
                            className="form-check-input"
                            type="checkbox"
                            id={`filter-${filter.id}`}
                            value={filter.id}
                            {...register("filters")}
                        />
                        <label className="form-check-label" htmlFor={`filter-${filter.id}`}>
                            {filter.name}
                        </label>
                    </div>
                ))}

                <h4 className="mt-3">Настройки изображения</h4>
                {numericField("width", "Ширина (необязательно)")}
                {numericField("height", "Высота (необязательно)")}

                <div className="mb-2">
                    <label className="form-label" htmlFor="font">Шрифт</label>
                    <input id="font" type="text" className="form-control" required {...register("font")}/>
                </div>

                <div className="mb-2">
                    <label className="form-label" htmlFor="colors">Цвета (через пробел или запятую)</label>
                    <input
                        id="colors"
                        type="text"
                        className="form-control"
                        placeholder="#003153 #6A5ACD #42AAFF"
                        required
                        {...register("colors")}
                    />
                </div>

                {numericField("baseFontSize", "Базовый размер шрифта", {required: true})}
                {numericField("weightStep", "Шаг увеличения шрифта", {required: true})}
                {numericField("wordPadding", "Отступ между словами", {required: true, min: 0})}

                <h4 className="mt-3">Настройки алгоритма</h4>
                {numericField("cellSize", "Размер ячейки", {required: true})}
                {numericField("searchStepPixels", "Шаг поиска (px)", {required: true, step: "any", min: 0.1})}
                {numericField("turnSpacingDivisor", "Делитель шага витка", {required: true, step: "any", min: 0.1})}

                <button type="submit" className="btn btn-primary mt-3" disabled={isSubmitting}>
                    {isSubmitting ? "Генерация..." : "Сгенерировать и скачать"}
                </button>
            </form>

            {error && (
                <div className="alert alert-danger mt-3" style={{whiteSpace: "pre-line"}}>
                    {error}
                </div>
            )}
        </div>
    );
}