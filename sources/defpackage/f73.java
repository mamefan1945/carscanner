package defpackage;

import java.io.File;
import java.io.IOException;
import java.util.ArrayList;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f73 {
    public final iu2 a;
    public final q23 b;
    public final u43 c;
    public final q23 d;
    public final j23 e;
    public final ml2 f;
    public final u73 g;

    public f73(iu2 iu2Var, q23 q23Var, u43 u43Var, q23 q23Var2, j23 j23Var, ml2 ml2Var, u73 u73Var) {
        this.a = iu2Var;
        this.b = q23Var;
        this.c = u43Var;
        this.d = q23Var2;
        this.e = j23Var;
        this.f = ml2Var;
        this.g = u73Var;
    }

    public final void a(final t63 t63Var) {
        String str = (String) t63Var.b;
        int i = t63Var.a;
        int i2 = t63Var.c;
        long j = t63Var.d;
        final iu2 iu2Var = this.a;
        iu2Var.getClass();
        File file = new File(iu2Var.c(i2, str, j), "_packs");
        String str2 = (String) t63Var.b;
        File file2 = new File(new File(iu2Var.c(i2, str2, j), "_slices"), "_metadata");
        if (!file.exists() || !file2.exists()) {
            throw new t13(b2.q("Cannot find pack files to move for pack ", str2, "."), i);
        }
        File fileI = iu2Var.i(i2, str2, j);
        fileI.mkdirs();
        if (!file.renameTo(fileI)) {
            throw new t13("Cannot move merged pack files to final location.", i);
        }
        new File(iu2Var.i(i2, str2, j), "merge.tmp").delete();
        File file3 = new File(iu2Var.i(i2, str2, j), "_metadata");
        file3.mkdirs();
        if (!file2.renameTo(file3)) {
            throw new t13("Cannot move metadata files to final location.", i);
        }
        boolean zA = this.f.a();
        q23 q23Var = this.d;
        if (zA) {
            try {
                this.g.b((String) t63Var.b, t63Var.c, t63Var.d, t63Var.e);
                ((Executor) q23Var.mo70a()).execute(new Runnable() { // from class: c73
                    @Override // java.lang.Runnable
                    public final void run() {
                        f73 f73Var = this.zza;
                        t63 t63Var2 = t63Var;
                        f73Var.a.a(t63Var2.c, (String) t63Var2.b, t63Var2.d);
                    }
                });
            } catch (IOException e) {
                throw new t13("Could not write asset pack version tag for pack " + str2 + ": " + e.getMessage(), i);
            }
        } else {
            ((Executor) q23Var.mo70a()).execute(new Runnable() { // from class: x63
                @Override // java.lang.Runnable
                public final void run() {
                    iu2 iu2Var2 = iu2Var;
                    ArrayList arrayListE = iu2Var2.e();
                    int size = arrayListE.size();
                    int i3 = 0;
                    while (i3 < size) {
                        Object obj = arrayListE.get(i3);
                        i3++;
                        File file4 = (File) obj;
                        if (file4.listFiles() != null) {
                            iu2.f(file4);
                            long jB = iu2.b(file4, false);
                            if (iu2Var2.b.a() != jB) {
                                try {
                                    new File(new File(file4, String.valueOf(jB)), "stale.tmp").createNewFile();
                                } catch (IOException unused) {
                                    iu2.c.b("Could not write staleness marker.", new Object[0]);
                                }
                            }
                            for (File file5 : file4.listFiles()) {
                                iu2.f(file5);
                            }
                        }
                    }
                }
            });
        }
        u43 u43Var = this.c;
        u43Var.getClass();
        u43Var.c(new g33(u43Var, str2, i2, j));
        this.e.a(str2);
        ((zm3) this.b.mo70a()).b(i, str2);
    }
}
