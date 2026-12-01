package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ma3 implements Cloneable {
    public final ra3 a;
    protected ra3 zza;

    public ma3(ra3 ra3Var) {
        this.a = ra3Var;
        if (ra3Var.f()) {
            jj1.h("Default instance must be immutable.");
            throw null;
        }
        this.zza = ra3Var.l();
    }

    public final ra3 a() {
        boolean zF = this.zza.f();
        ra3 ra3Var = this.zza;
        if (zF) {
            ra3Var.n();
            ra3Var = this.zza;
        }
        ra3Var.getClass();
        if (ra3.g(ra3Var, true)) {
            return ra3Var;
        }
        throw new id3();
    }

    public final void b() {
        if (this.zza.f()) {
            return;
        }
        ra3 ra3VarL = this.a.l();
        nc3.c.a(ra3VarL.getClass()).i(ra3VarL, this.zza);
        this.zza = ra3VarL;
    }

    public final Object clone() {
        ma3 ma3Var = (ma3) this.a.h(5);
        boolean zF = this.zza.f();
        ra3 ra3Var = this.zza;
        if (zF) {
            ra3Var.n();
            ra3Var = this.zza;
        }
        ma3Var.zza = ra3Var;
        return ma3Var;
    }
}
