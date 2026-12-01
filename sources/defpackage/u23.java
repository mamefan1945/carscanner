package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class u23 implements s43 {
    public final /* synthetic */ u43 zza;
    public final /* synthetic */ int zzb;

    public /* synthetic */ u23(u43 u43Var, int i) {
        this.zza = u43Var;
        this.zzb = i;
    }

    @Override // defpackage.s43
    public final Object a() {
        u43 u43Var = this.zza;
        int i = this.zzb;
        iu2 iu2Var = u43Var.a;
        n43 n43VarB = u43Var.b(i);
        int i2 = n43VarB.b;
        l43 l43Var = n43VarB.c;
        int i3 = l43Var.d;
        long j = l43Var.b;
        String str = l43Var.a;
        if (i3 != 5 && i3 != 6 && i3 != 4) {
            throw new t13(String.format("Could not safely delete session %d because it is not in a terminal state.", Integer.valueOf(i)), i);
        }
        if (iu2Var.c(i2, str, j).exists()) {
            iu2.g(iu2Var.c(i2, str, j));
        }
        int i4 = l43Var.d;
        if ((i4 != 5 && i4 != 6) || !iu2Var.i(i2, str, j).exists()) {
            return null;
        }
        iu2.g(iu2Var.i(i2, str, j));
        return null;
    }
}
