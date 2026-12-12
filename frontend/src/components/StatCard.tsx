import type { LucideIcon } from "lucide-react";

export default function StatCard({ label, value, hint, icon: Icon, tone }: { label: string; value: string | number; hint: string; icon: LucideIcon; tone: "blue" | "violet" | "green" | "orange" }) {
  return <div className="stat-card"><div className={`stat-icon ${tone}`}><Icon size={20}/></div><div className="stat-label">{label}</div><div className="stat-value">{value}</div><div className="stat-hint">{hint}</div></div>;
}