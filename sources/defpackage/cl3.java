package defpackage;

import java.io.IOException;
import java.util.Arrays;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class cl3 {
    public static final gy2 a;
    public static final /* synthetic */ int zza = 0;

    static {
        int i = ej3.zza;
        a = new gy2((byte) 20);
    }

    public static void a(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    int iIntValue = ((Integer) list.get(i2)).intValue();
                    ij3Var.s(i, (iIntValue >> 31) ^ (iIntValue + iIntValue));
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int iB = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                int iIntValue2 = ((Integer) list.get(i3)).intValue();
                iB += jj3.b((iIntValue2 >> 31) ^ (iIntValue2 + iIntValue2));
            }
            ij3Var.t(iB);
            while (i2 < list.size()) {
                int iIntValue3 = ((Integer) list.get(i2)).intValue();
                ij3Var.t((iIntValue3 >> 31) ^ (iIntValue3 + iIntValue3));
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                int iE = wj3Var.e(i2);
                ij3Var.s(i, (iE >> 31) ^ (iE + iE));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iB2 = 0;
        for (int i4 = 0; i4 < wj3Var.c; i4++) {
            int iE2 = wj3Var.e(i4);
            iB2 += jj3.b((iE2 >> 31) ^ (iE2 + iE2));
        }
        ij3Var.t(iB2);
        while (i2 < wj3Var.c) {
            int iE3 = wj3Var.e(i2);
            ij3Var.t((iE3 >> 31) ^ (iE3 + iE3));
            i2++;
        }
    }

    public static void b(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                long jLongValue = ((Long) list.get(i2)).longValue();
                ij3Var.u(i, (jLongValue >> 63) ^ (jLongValue + jLongValue));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iC = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            long jLongValue2 = ((Long) list.get(i3)).longValue();
            iC += jj3.c((jLongValue2 >> 63) ^ (jLongValue2 + jLongValue2));
        }
        ij3Var.t(iC);
        while (i2 < list.size()) {
            long jLongValue3 = ((Long) list.get(i2)).longValue();
            ij3Var.v((jLongValue3 >> 63) ^ (jLongValue3 + jLongValue3));
            i2++;
        }
    }

    public static void c(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    ij3Var.s(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int iB = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iB += jj3.b(((Integer) list.get(i3)).intValue());
            }
            ij3Var.t(iB);
            while (i2 < list.size()) {
                ij3Var.t(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                ij3Var.s(i, wj3Var.e(i2));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iB2 = 0;
        for (int i4 = 0; i4 < wj3Var.c; i4++) {
            iB2 += jj3.b(wj3Var.e(i4));
        }
        ij3Var.t(iB2);
        while (i2 < wj3Var.c) {
            ij3Var.t(wj3Var.e(i2));
            i2++;
        }
    }

    public static void d(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.u(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iC = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            iC += jj3.c(((Long) list.get(i3)).longValue());
        }
        ij3Var.t(iC);
        while (i2 < list.size()) {
            ij3Var.v(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static boolean e(Object obj, Object obj2) {
        if (obj != obj2) {
            return obj != null && obj.equals(obj2);
        }
        return true;
    }

    public static int f(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof wj3)) {
            int iC = 0;
            while (i < size) {
                iC += jj3.c(((Integer) list.get(i)).intValue());
                i++;
            }
            return iC;
        }
        wj3 wj3Var = (wj3) list;
        int iC2 = 0;
        while (i < size) {
            iC2 += jj3.c(wj3Var.e(i));
            i++;
        }
        return iC2;
    }

    public static int g(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (jj3.b(i << 3) + 4) * size;
    }

    public static int h(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (jj3.b(i << 3) + 8) * size;
    }

    public static int i(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof wj3)) {
            int iC = 0;
            while (i < size) {
                iC += jj3.c(((Integer) list.get(i)).intValue());
                i++;
            }
            return iC;
        }
        wj3 wj3Var = (wj3) list;
        int iC2 = 0;
        while (i < size) {
            iC2 += jj3.c(wj3Var.e(i));
            i++;
        }
        return iC2;
    }

    public static int j(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iC = 0;
        for (int i = 0; i < size; i++) {
            iC += jj3.c(((Long) list.get(i)).longValue());
        }
        return iC;
    }

    public static int k(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof wj3)) {
            int iB = 0;
            while (i < size) {
                int iIntValue = ((Integer) list.get(i)).intValue();
                iB += jj3.b((iIntValue >> 31) ^ (iIntValue + iIntValue));
                i++;
            }
            return iB;
        }
        wj3 wj3Var = (wj3) list;
        int iB2 = 0;
        while (i < size) {
            int iE = wj3Var.e(i);
            iB2 += jj3.b((iE >> 31) ^ (iE + iE));
            i++;
        }
        return iB2;
    }

    public static int l(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iC = 0;
        for (int i = 0; i < size; i++) {
            long jLongValue = ((Long) list.get(i)).longValue();
            iC += jj3.c((jLongValue >> 63) ^ (jLongValue + jLongValue));
        }
        return iC;
    }

    public static int m(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof wj3)) {
            int iB = 0;
            while (i < size) {
                iB += jj3.b(((Integer) list.get(i)).intValue());
                i++;
            }
            return iB;
        }
        wj3 wj3Var = (wj3) list;
        int iB2 = 0;
        while (i < size) {
            iB2 += jj3.b(wj3Var.e(i));
            i++;
        }
        return iB2;
    }

    public static int n(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iC = 0;
        for (int i = 0; i < size; i++) {
            iC += jj3.c(((Long) list.get(i)).longValue());
        }
        return iC;
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public static void o(Object obj, Object obj2) {
        vj3 vj3Var = (vj3) obj;
        gl3 gl3Var = vj3Var.zzc;
        gl3 gl3Var2 = ((vj3) obj2).zzc;
        gl3 gl3Var3 = gl3.e;
        if (!gl3Var3.equals(gl3Var2)) {
            if (gl3Var3.equals(gl3Var)) {
                gl3Var.getClass();
                gl3Var2.getClass();
                int[] iArrCopyOf = Arrays.copyOf(gl3Var.a, 0);
                System.arraycopy(gl3Var2.a, 0, iArrCopyOf, 0, 0);
                Object[] objArrCopyOf = Arrays.copyOf(gl3Var.b, 0);
                System.arraycopy(gl3Var2.b, 0, objArrCopyOf, 0, 0);
                gl3Var = new gl3(iArrCopyOf, objArrCopyOf, true);
            } else {
                gl3Var.getClass();
                if (!gl3Var2.equals(gl3Var3)) {
                    if (!gl3Var.d) {
                        kq0.g();
                        return;
                    } else {
                        System.arraycopy(gl3Var2.a, 0, gl3Var.a, 0, 0);
                        System.arraycopy(gl3Var2.b, 0, gl3Var.b, 0, 0);
                    }
                }
            }
        }
        vj3Var.zzc = gl3Var;
    }

    public static void p(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        byte[] bArr = ij3Var.d;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                byte bBooleanValue = ((Boolean) list.get(i2)).booleanValue();
                ij3Var.e(11);
                ij3Var.h(i << 3);
                int i3 = ij3Var.f;
                bArr[i3] = bBooleanValue;
                ij3Var.f = i3 + 1;
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i4 = 0;
        for (int i5 = 0; i5 < list.size(); i5++) {
            ((Boolean) list.get(i5)).getClass();
            i4++;
        }
        ij3Var.t(i4);
        while (i2 < list.size()) {
            byte bBooleanValue2 = ((Boolean) list.get(i2)).booleanValue();
            if (ij3Var.f == ij3Var.e) {
                ij3Var.d();
            }
            int i6 = ij3Var.f;
            bArr[i6] = bBooleanValue2;
            ij3Var.f = i6 + 1;
            i2++;
        }
    }

    public static void q(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.m(i, Double.doubleToRawLongBits(((Double) list.get(i2)).doubleValue()));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Double) list.get(i4)).getClass();
            i3 += 8;
        }
        ij3Var.t(i3);
        while (i2 < list.size()) {
            ij3Var.n(Double.doubleToRawLongBits(((Double) list.get(i2)).doubleValue()));
            i2++;
        }
    }

    public static void r(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    ij3Var.o(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int iC = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iC += jj3.c(((Integer) list.get(i3)).intValue());
            }
            ij3Var.t(iC);
            while (i2 < list.size()) {
                ij3Var.p(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                ij3Var.o(i, wj3Var.e(i2));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iC2 = 0;
        for (int i4 = 0; i4 < wj3Var.c; i4++) {
            iC2 += jj3.c(wj3Var.e(i4));
        }
        ij3Var.t(iC2);
        while (i2 < wj3Var.c) {
            ij3Var.p(wj3Var.e(i2));
            i2++;
        }
    }

    public static void s(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    ij3Var.k(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int i3 = 0;
            for (int i4 = 0; i4 < list.size(); i4++) {
                ((Integer) list.get(i4)).getClass();
                i3 += 4;
            }
            ij3Var.t(i3);
            while (i2 < list.size()) {
                ij3Var.l(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                ij3Var.k(i, wj3Var.e(i2));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i5 = 0;
        for (int i6 = 0; i6 < wj3Var.c; i6++) {
            wj3Var.e(i6);
            i5 += 4;
        }
        ij3Var.t(i5);
        while (i2 < wj3Var.c) {
            ij3Var.l(wj3Var.e(i2));
            i2++;
        }
    }

    public static void t(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.m(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Long) list.get(i4)).getClass();
            i3 += 8;
        }
        ij3Var.t(i3);
        while (i2 < list.size()) {
            ij3Var.n(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static void u(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.k(i, Float.floatToRawIntBits(((Float) list.get(i2)).floatValue()));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Float) list.get(i4)).getClass();
            i3 += 4;
        }
        ij3Var.t(i3);
        while (i2 < list.size()) {
            ij3Var.l(Float.floatToRawIntBits(((Float) list.get(i2)).floatValue()));
            i2++;
        }
    }

    public static void v(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    ij3Var.o(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int iC = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iC += jj3.c(((Integer) list.get(i3)).intValue());
            }
            ij3Var.t(iC);
            while (i2 < list.size()) {
                ij3Var.p(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                ij3Var.o(i, wj3Var.e(i2));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iC2 = 0;
        for (int i4 = 0; i4 < wj3Var.c; i4++) {
            iC2 += jj3.c(wj3Var.e(i4));
        }
        ij3Var.t(iC2);
        while (i2 < wj3Var.c) {
            ij3Var.p(wj3Var.e(i2));
            i2++;
        }
    }

    public static void w(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.u(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int iC = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            iC += jj3.c(((Long) list.get(i3)).longValue());
        }
        ij3Var.t(iC);
        while (i2 < list.size()) {
            ij3Var.v(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static void x(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof wj3)) {
            if (!z) {
                while (i2 < list.size()) {
                    ij3Var.k(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            ij3Var.r(i, 2);
            int i3 = 0;
            for (int i4 = 0; i4 < list.size(); i4++) {
                ((Integer) list.get(i4)).getClass();
                i3 += 4;
            }
            ij3Var.t(i3);
            while (i2 < list.size()) {
                ij3Var.l(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        wj3 wj3Var = (wj3) list;
        if (!z) {
            while (i2 < wj3Var.c) {
                ij3Var.k(i, wj3Var.e(i2));
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i5 = 0;
        for (int i6 = 0; i6 < wj3Var.c; i6++) {
            wj3Var.e(i6);
            i5 += 4;
        }
        ij3Var.t(i5);
        while (i2 < wj3Var.c) {
            ij3Var.l(wj3Var.e(i2));
            i2++;
        }
    }

    public static void y(int i, List list, qw2 qw2Var, boolean z) throws IOException {
        if (list == null || list.isEmpty()) {
            return;
        }
        ij3 ij3Var = (ij3) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                ij3Var.m(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        ij3Var.r(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Long) list.get(i4)).getClass();
            i3 += 8;
        }
        ij3Var.t(i3);
        while (i2 < list.size()) {
            ij3Var.n(((Long) list.get(i2)).longValue());
            i2++;
        }
    }
}
