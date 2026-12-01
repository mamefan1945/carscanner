package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l03 implements x23 {
    public final /* synthetic */ byte a;
    public x23 b;

    public l03(qw2 qw2Var) {
        this.a = (byte) 0;
        qw2 qw2Var2 = new qw2(qw2Var, (byte) 16);
        byte b = 1;
        x23 x23VarC = q23.c(new q13(qw2Var2, b));
        x23 x23VarC2 = q23.c(new g9((Object) qw2Var2, (Object) x23VarC, (byte) 25));
        x23 x23VarC3 = q23.c(aj2.b);
        x23 x23VarC4 = q23.c(d72.c);
        x23 x23VarC5 = q23.c(new ao(x23VarC2, x23VarC, x23VarC4, (byte) 15));
        x23 x23VarC6 = q23.c(new pq2(qw2Var2, x23VarC3, x23VarC5, (byte) 0));
        byte b2 = 3;
        x23 x23VarC7 = q23.c(new q13(qw2Var2, b2));
        l03 l03Var = new l03();
        x23 x23VarC8 = q23.c(nr2.d);
        x23 x23VarC9 = q23.c(new vn(x23VarC2, l03Var, x23VarC3, x23VarC8, (byte) 7));
        l03 l03Var2 = new l03();
        x23 x23VarC10 = q23.c(new cu2(x23VarC2, l03Var, l03Var2, x23VarC3, x23VarC5, (byte) 1));
        x23 x23VarC11 = q23.c(new l03(x23VarC2, b2));
        byte b3 = 2;
        x23 x23VarC12 = q23.c(new jn2(x23VarC9, l03Var, x23VarC10, x23VarC11, q23.c(new l03(x23VarC2, b3)), q23.c(new mt2(x23VarC2, l03Var, x23VarC9, x23VarC8, x23VarC3, x23VarC4, x23VarC5, (byte) 2)), q23.c(new k23(x23VarC2, l03Var)), q23.c(new cu2(x23VarC2, l03Var, x23VarC9, x23VarC8, x23VarC3, (byte) 2)), q23.c(new vn(x23VarC9, x23VarC2, q23.c(new qw2(l03Var, (byte) 4)), x23VarC4, (byte) 8)), (byte) 3));
        x23 x23VarC13 = q23.c(ah2.c);
        x23 x23VarC14 = q23.c(new jn2(qw2Var2, x23VarC9, x23VarC12, l03Var, x23VarC3, x23VarC13, x23VarC8, q23.c(uy1.c), x23VarC5, b3));
        if (l03Var2.b != null) {
            throw new IllegalStateException();
        }
        l03Var2.b = x23VarC14;
        x23 x23VarC15 = q23.c(new pq2(qw2Var2, x23VarC6, q23.c(new mt2(x23VarC7, l03Var2, x23VarC3, qw2Var2, x23VarC, x23VarC8, x23VarC5, (byte) 1)), b));
        if (l03Var.b != null) {
            throw new IllegalStateException();
        }
        l03Var.b = x23VarC15;
        this.b = q23.c(new vn(qw2Var2, x23VarC2, q23.c(new jh3(x23VarC2, l03Var, l03Var2, q23.c(new q13(qw2Var2, (byte) 2)), x23VarC9, x23VarC3, x23VarC13, x23VarC8, x23VarC4, x23VarC5)), q23.c(new q13(qw2Var2, (byte) 0)), (byte) 6));
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        switch (this.a) {
            case 1:
                x23 x23Var = this.b;
                if (x23Var != null) {
                    return x23Var.mo70a();
                }
                throw new IllegalStateException();
            case 2:
                return new k63((iu2) this.b.mo70a());
            default:
                return new l93((iu2) this.b.mo70a());
        }
    }

    public /* synthetic */ l03(x23 x23Var, byte b) {
        this.a = b;
        this.b = x23Var;
    }

    public /* synthetic */ l03() {
        this.a = (byte) 1;
    }
}
