package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class qp {
    public final Throwable cancelCause;
    public final aj cancelHandler;
    public final Object idempotentResume;
    public final hf0 onCancellation;
    public final Object result;

    public /* synthetic */ qp(Object obj, aj ajVar, hf0 hf0Var, Throwable th, int i) {
        this(obj, (i & 2) != 0 ? null : ajVar, (i & 4) != 0 ? null : hf0Var, (Object) null, (i & 16) != 0 ? null : th);
    }

    public static qp a(qp qpVar, aj ajVar, Throwable th, int i) {
        Object obj = qpVar.result;
        if ((i & 2) != 0) {
            ajVar = qpVar.cancelHandler;
        }
        aj ajVar2 = ajVar;
        hf0 hf0Var = qpVar.onCancellation;
        Object obj2 = qpVar.idempotentResume;
        if ((i & 16) != 0) {
            th = qpVar.cancelCause;
        }
        return new qp(obj, ajVar2, hf0Var, obj2, th);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof qp)) {
            return false;
        }
        qp qpVar = (qp) obj;
        return im0.c(this.result, qpVar.result) && im0.c(this.cancelHandler, qpVar.cancelHandler) && im0.c(this.onCancellation, qpVar.onCancellation) && im0.c(this.idempotentResume, qpVar.idempotentResume) && im0.c(this.cancelCause, qpVar.cancelCause);
    }

    public final int hashCode() {
        Object obj = this.result;
        int iHashCode = (obj == null ? 0 : obj.hashCode()) * 31;
        aj ajVar = this.cancelHandler;
        int iHashCode2 = (iHashCode + (ajVar == null ? 0 : ajVar.hashCode())) * 31;
        hf0 hf0Var = this.onCancellation;
        int iHashCode3 = (iHashCode2 + (hf0Var == null ? 0 : hf0Var.hashCode())) * 31;
        Object obj2 = this.idempotentResume;
        int iHashCode4 = (iHashCode3 + (obj2 == null ? 0 : obj2.hashCode())) * 31;
        Throwable th = this.cancelCause;
        return iHashCode4 + (th != null ? th.hashCode() : 0);
    }

    public final String toString() {
        return "CompletedContinuation(result=" + this.result + ", cancelHandler=" + this.cancelHandler + ", onCancellation=" + this.onCancellation + ", idempotentResume=" + this.idempotentResume + ", cancelCause=" + this.cancelCause + ')';
    }

    public qp(Object obj, aj ajVar, hf0 hf0Var, Object obj2, Throwable th) {
        this.result = obj;
        this.cancelHandler = ajVar;
        this.onCancellation = hf0Var;
        this.idempotentResume = obj2;
        this.cancelCause = th;
    }
}
