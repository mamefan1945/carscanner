package defpackage;

import kotlin.reflect.KCallable;
import kotlin.reflect.KFunction;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class of0 extends ui implements nf0, KFunction {
    public final byte f;

    /* JADX WARN: Multi-variable type inference failed */
    public of0(int i, Object obj, Class cls, String str, String str2, int i2) {
        super(obj, cls, str, str2, (i2 & 1) == 1);
        this.f = i;
    }

    @Override // defpackage.nf0
    public final int a() {
        return this.f;
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof of0) {
            of0 of0Var = (of0) obj;
            return this.c.equals(of0Var.c) && this.d.equals(of0Var.d) && im0.c(this.receiver, of0Var.receiver) && e().equals(of0Var.e());
        }
        if (obj instanceof KFunction) {
            return obj.equals(b());
        }
        return false;
    }

    @Override // defpackage.ui
    public final KCallable f() {
        return (KFunction) super.f();
    }

    public final int hashCode() {
        e();
        return this.d.hashCode() + ((this.c.hashCode() + (e().hashCode() * 31)) * 31);
    }

    @Override // kotlin.reflect.KFunction
    public final boolean isExternal() {
        return ((KFunction) super.f()).isExternal();
    }

    @Override // kotlin.reflect.KFunction
    public final boolean isInfix() {
        return ((KFunction) super.f()).isInfix();
    }

    @Override // kotlin.reflect.KFunction
    public final boolean isInline() {
        return ((KFunction) super.f()).isInline();
    }

    @Override // kotlin.reflect.KFunction
    public final boolean isOperator() {
        return ((KFunction) super.f()).isOperator();
    }

    @Override // defpackage.ui, kotlin.reflect.KCallable
    public final boolean isSuspend() {
        return ((KFunction) super.f()).isSuspend();
    }

    public final String toString() {
        KCallable kCallableB = b();
        if (kCallableB != this) {
            return kCallableB.toString();
        }
        String str = this.c;
        return "<init>".equals(str) ? "constructor (Kotlin reflection is not available)" : b2.q("function ", str, " (Kotlin reflection is not available)");
    }

    public of0(int i, Class cls, String str, String str2, int i2) {
        this(i, ui.NO_RECEIVER, cls, str, str2, i2);
    }
}
