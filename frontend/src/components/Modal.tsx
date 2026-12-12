import type { FormEvent, ReactNode } from "react";
import { X } from "lucide-react";

export default function Modal({ title, subtitle, onClose, onSubmit, children, submitLabel = "Сохранить" }: { title: string; subtitle?: string; onClose: () => void; onSubmit: (event: FormEvent<HTMLFormElement>) => void; children: ReactNode; submitLabel?: string }) {
  return <div className="modal-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}><form className="modal" onSubmit={onSubmit}><div className="modal-head"><div><h2>{title}</h2>{subtitle && <p>{subtitle}</p>}</div><button type="button" className="icon-button" onClick={onClose} aria-label="Закрыть"><X size={19}/></button></div><div className="modal-body">{children}</div><div className="modal-actions"><button type="button" className="btn btn-secondary" onClick={onClose}>Отмена</button><button className="btn btn-primary" type="submit">{submitLabel}</button></div></form></div>;
}