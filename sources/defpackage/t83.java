package defpackage;

import java.io.File;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t83 {
    public final iu2 a;
    public final q23 b;
    public final u43 c;
    public final q23 d;
    public final j23 e;

    public t83(iu2 iu2Var, q23 q23Var, u43 u43Var, q23 q23Var2, j23 j23Var) {
        this.a = iu2Var;
        this.b = q23Var;
        this.c = u43Var;
        this.d = q23Var2;
        this.e = j23Var;
    }

    public final void a(final l83 l83Var) {
        String str = (String) l83Var.b;
        int i = l83Var.d;
        int i2 = l83Var.a;
        int i3 = l83Var.c;
        long j = l83Var.e;
        iu2 iu2Var = this.a;
        File fileI = iu2Var.i(i3, str, j);
        if (!fileI.exists()) {
            throw new t13("Cannot find pack files to promote for pack " + str + " at " + fileI.getAbsolutePath(), i2);
        }
        File fileI2 = iu2Var.i(i, str, j);
        fileI2.mkdirs();
        if (fileI.renameTo(fileI2)) {
            ((Executor) this.d.mo70a()).execute(new Runnable() { // from class: p83
                @Override // java.lang.Runnable
                public final void run() {
                    t83 t83Var = this.zza;
                    l83 l83Var2 = l83Var;
                    t83Var.a.a(l83Var2.d, (String) l83Var2.b, l83Var2.e);
                }
            });
            u43 u43Var = this.c;
            u43Var.getClass();
            u43Var.c(new g33(u43Var, str, i, j));
            this.e.a(str);
            ((zm3) this.b.mo70a()).b(i2, str);
            return;
        }
        throw new t13("Cannot promote pack " + str + " from " + fileI.getAbsolutePath() + " to " + fileI2.getAbsolutePath(), i2);
    }
}
