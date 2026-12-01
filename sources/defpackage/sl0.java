package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class sl0 implements tl0 {
    public final long a;
    public final int b;

    public sl0(long j, int i) {
        this.a = j;
        this.b = i;
    }

    @Override // defpackage.tl0
    public final ol0 toInstant() {
        nl0 nl0Var = ol0.Companion;
        nl0Var.getClass();
        ol0 ol0Var = ol0.c;
        long j = ol0Var.a;
        long j2 = this.a;
        if (j2 >= j) {
            nl0Var.getClass();
            ol0 ol0Var2 = ol0.d;
            if (j2 <= ol0Var2.a) {
                nl0Var.getClass();
                long j3 = this.b;
                long j4 = j3 / 1000000000;
                if ((j3 ^ 1000000000) < 0 && j4 * 1000000000 != j3) {
                    j4--;
                }
                long j5 = j2 + j4;
                if ((j2 ^ j5) < 0 && (j4 ^ j2) >= 0) {
                    nl0Var.getClass();
                    return j2 > 0 ? ol0Var2 : ol0Var;
                }
                if (j5 < -31557014167219200L) {
                    return ol0Var;
                }
                if (j5 > 31556889864403199L) {
                    return ol0Var2;
                }
                long j6 = j3 % 1000000000;
                return new ol0(j5, (int) (j6 + ((((j6 ^ 1000000000) & ((-j6) | j6)) >> 63) & 1000000000)));
            }
        }
        throw new ql0("The parsed date is outside the range representable by Instant (Unix epoch second " + j2 + ')');
    }
}
