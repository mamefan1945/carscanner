package defpackage;

import kotlin.reflect.KCallable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class de1 extends ui implements qp0 {
    public final boolean f;

    public de1(Object obj, Class cls, String str, String str2, int i) {
        super(obj, cls, str, str2, (i & 1) == 1);
        this.f = false;
    }

    @Override // defpackage.ui
    public final KCallable b() {
        return this.f ? this : super.b();
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof de1) {
            de1 de1Var = (de1) obj;
            return e().equals(de1Var.e()) && this.c.equals(de1Var.c) && this.d.equals(de1Var.d) && im0.c(this.receiver, de1Var.receiver);
        }
        if (obj instanceof qp0) {
            return obj.equals(b());
        }
        return false;
    }

    @Override // defpackage.ui
    public final KCallable f() {
        if (!this.f) {
            return (qp0) super.f();
        }
        gi0.i("Kotlin reflection is not yet supported for synthetic Java properties. Please follow/upvote https://youtrack.jetbrains.com/issue/KT-55980");
        return null;
    }

    public final int hashCode() {
        return this.d.hashCode() + ((this.c.hashCode() + (e().hashCode() * 31)) * 31);
    }

    public final String toString() {
        KCallable kCallableB = b();
        return kCallableB != this ? kCallableB.toString() : b2.s(new StringBuilder("property "), this.c, " (Kotlin reflection is not available)");
    }
}
