package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qk3 implements bl3 {
    public final cj3 a;
    public final gy2 b;

    public qk3(gy2 gy2Var, cj3 cj3Var) {
        gy2 gy2Var2 = rj3.a;
        this.b = gy2Var;
        this.a = cj3Var;
    }

    @Override // defpackage.bl3
    public final void a(Object obj) {
        this.b.getClass();
        gl3 gl3Var = ((vj3) obj).zzc;
        if (gl3Var.d) {
            gl3Var.d = false;
        }
        gy2 gy2Var = rj3.a;
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.bl3
    public final vj3 b() {
        cj3 cj3Var = this.a;
        if (cj3Var instanceof vj3) {
            return (vj3) ((vj3) cj3Var).f(4);
        }
        uj3 uj3Var = (uj3) ((vj3) cj3Var).f(5);
        boolean zE = uj3Var.zza.e();
        vj3 vj3Var = uj3Var.zza;
        if (!zE) {
            return vj3Var;
        }
        vj3Var.j();
        return uj3Var.zza;
    }

    @Override // defpackage.bl3
    public final void c(Object obj, Object obj2) {
        cl3.o(obj, obj2);
    }

    @Override // defpackage.bl3
    public final boolean d(vj3 vj3Var, vj3 vj3Var2) {
        return vj3Var.zzc.equals(vj3Var2.zzc);
    }

    @Override // defpackage.bl3
    public final boolean e(Object obj) {
        obj.getClass();
        throw new ClassCastException();
    }

    @Override // defpackage.bl3
    public final int f(cj3 cj3Var) {
        gl3 gl3Var = ((vj3) cj3Var).zzc;
        int i = gl3Var.c;
        if (i != -1) {
            return i;
        }
        gl3Var.c = 0;
        return 0;
    }

    @Override // defpackage.bl3
    public final int g(vj3 vj3Var) {
        vj3Var.zzc.getClass();
        return 506991;
    }

    @Override // defpackage.bl3
    public final void h(Object obj, qw2 qw2Var) {
        obj.getClass();
        throw new ClassCastException();
    }
}
