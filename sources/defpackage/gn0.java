package defpackage;

import java.util.concurrent.CancellationException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class gn0 extends CancellationException {
    public final transient pn0 a;

    public gn0(String str, Throwable th, pn0 pn0Var) {
        super(str);
        this.a = pn0Var;
        if (th != null) {
            initCause(th);
        }
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof gn0)) {
            return false;
        }
        gn0 gn0Var = (gn0) obj;
        if (!im0.c(gn0Var.getMessage(), getMessage())) {
            return false;
        }
        Object obj2 = gn0Var.a;
        if (obj2 == null) {
            obj2 = z61.INSTANCE;
        }
        Object obj3 = this.a;
        if (obj3 == null) {
            obj3 = z61.INSTANCE;
        }
        return im0.c(obj2, obj3) && im0.c(gn0Var.getCause(), getCause());
    }

    @Override // java.lang.Throwable
    public final Throwable fillInStackTrace() {
        setStackTrace(new StackTraceElement[0]);
        return this;
    }

    public final int hashCode() {
        String message = getMessage();
        message.getClass();
        int iHashCode = message.hashCode() * 31;
        Object obj = this.a;
        if (obj == null) {
            obj = z61.INSTANCE;
        }
        int iHashCode2 = (obj.hashCode() + iHashCode) * 31;
        Throwable cause = getCause();
        return iHashCode2 + (cause != null ? cause.hashCode() : 0);
    }

    @Override // java.lang.Throwable
    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(super.toString());
        sb.append("; job=");
        Object obj = this.a;
        if (obj == null) {
            obj = z61.INSTANCE;
        }
        sb.append(obj);
        return sb.toString();
    }
}
