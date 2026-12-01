package defpackage;

import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j53 extends ra3 {
    private static final j53 zzb;
    private ab3 zzd = oc3.e;

    static {
        j53 j53Var = new j53();
        zzb = j53Var;
        ra3.p(j53.class, j53Var);
    }

    public static h53 q() {
        return (h53) zzb.i();
    }

    public static void r(j53 j53Var, ArrayList arrayList) {
        ab3 ab3VarA = j53Var.zzd;
        if (!((b63) ab3VarA).a) {
            int size = ab3VarA.size();
            ab3VarA = ab3VarA.a(size + size);
            j53Var.zzd = ab3VarA;
        }
        Charset charset = eb3.a;
        int size2 = arrayList.size();
        if (ab3VarA instanceof ArrayList) {
            ((ArrayList) ab3VarA).ensureCapacity(ab3VarA.size() + size2);
        } else if (ab3VarA instanceof oc3) {
            oc3 oc3Var = (oc3) ab3VarA;
            int i = oc3Var.c + size2;
            int length = oc3Var.b.length;
            if (i > length) {
                if (length != 0) {
                    while (length < i) {
                        length = Math.max(((length * 3) / 2) + 1, 10);
                    }
                    oc3Var.b = Arrays.copyOf(oc3Var.b, length);
                } else {
                    oc3Var.b = new Object[Math.max(i, 10)];
                }
            }
        }
        int size3 = ab3VarA.size();
        int size4 = arrayList.size();
        for (int i2 = 0; i2 < size4; i2++) {
            Object obj = arrayList.get(i2);
            if (obj == null) {
                String strK = b2.k(ab3VarA.size() - size3, "Element at index ", " is null.");
                int size5 = ab3VarA.size();
                while (true) {
                    size5--;
                    if (size5 < size3) {
                        cs.h(strK);
                        return;
                    }
                    ab3VarA.remove(size5);
                }
            } else {
                ab3VarA.add(obj);
            }
        }
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0001\u0000\u0000\u0001\u0001\u0001\u0000\u0001\u0000\u0001\u001b", new Object[]{"zzd", d53.class});
        }
        if (i2 == 3) {
            return new j53();
        }
        if (i2 == 4) {
            return new h53(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
