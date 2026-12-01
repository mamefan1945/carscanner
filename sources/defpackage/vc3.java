package defpackage;

import java.util.Arrays;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class vc3 {
    public static final wx2 a;
    public static final /* synthetic */ int zza = 0;

    static {
        int i = e63.zza;
        a = new wx2((byte) 14);
    }

    public static void a(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.h(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Long) list.get(i4)).getClass();
            i3 += 8;
        }
        s83Var.o(i3);
        while (i2 < list.size()) {
            s83Var.i(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static void b(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    int iIntValue = ((Integer) list.get(i2)).intValue();
                    s83Var.n(i, (iIntValue >> 31) ^ (iIntValue + iIntValue));
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int iC = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                int iIntValue2 = ((Integer) list.get(i3)).intValue();
                iC += y83.c((iIntValue2 >> 31) ^ (iIntValue2 + iIntValue2));
            }
            s83Var.o(iC);
            while (i2 < list.size()) {
                int iIntValue3 = ((Integer) list.get(i2)).intValue();
                s83Var.o((iIntValue3 >> 31) ^ (iIntValue3 + iIntValue3));
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                int iE = ta3Var.e(i2);
                s83Var.n(i, (iE >> 31) ^ (iE + iE));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iC2 = 0;
        for (int i4 = 0; i4 < ta3Var.c; i4++) {
            int iE2 = ta3Var.e(i4);
            iC2 += y83.c((iE2 >> 31) ^ (iE2 + iE2));
        }
        s83Var.o(iC2);
        while (i2 < ta3Var.c) {
            int iE3 = ta3Var.e(i2);
            s83Var.o((iE3 >> 31) ^ (iE3 + iE3));
            i2++;
        }
    }

    public static void c(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                long jLongValue = ((Long) list.get(i2)).longValue();
                s83Var.p(i, (jLongValue >> 63) ^ (jLongValue + jLongValue));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iA = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            long jLongValue2 = ((Long) list.get(i3)).longValue();
            iA += y83.a((jLongValue2 >> 63) ^ (jLongValue2 + jLongValue2));
        }
        s83Var.o(iA);
        while (i2 < list.size()) {
            long jLongValue3 = ((Long) list.get(i2)).longValue();
            s83Var.q((jLongValue3 >> 63) ^ (jLongValue3 + jLongValue3));
            i2++;
        }
    }

    public static void d(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    s83Var.n(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int iC = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iC += y83.c(((Integer) list.get(i3)).intValue());
            }
            s83Var.o(iC);
            while (i2 < list.size()) {
                s83Var.o(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                s83Var.n(i, ta3Var.e(i2));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iC2 = 0;
        for (int i4 = 0; i4 < ta3Var.c; i4++) {
            iC2 += y83.c(ta3Var.e(i4));
        }
        s83Var.o(iC2);
        while (i2 < ta3Var.c) {
            s83Var.o(ta3Var.e(i2));
            i2++;
        }
    }

    public static void e(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.p(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iA = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            iA += y83.a(((Long) list.get(i3)).longValue());
        }
        s83Var.o(iA);
        while (i2 < list.size()) {
            s83Var.q(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static boolean f(Object obj, Object obj2) {
        if (obj != obj2) {
            return obj != null && obj.equals(obj2);
        }
        return true;
    }

    public static int g(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof ta3)) {
            int iA = 0;
            while (i < size) {
                iA += y83.a(((Integer) list.get(i)).intValue());
                i++;
            }
            return iA;
        }
        ta3 ta3Var = (ta3) list;
        int iA2 = 0;
        while (i < size) {
            iA2 += y83.a(ta3Var.e(i));
            i++;
        }
        return iA2;
    }

    public static int h(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (y83.c(i << 3) + 4) * size;
    }

    public static int i(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (y83.c(i << 3) + 8) * size;
    }

    public static int j(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof ta3)) {
            int iA = 0;
            while (i < size) {
                iA += y83.a(((Integer) list.get(i)).intValue());
                i++;
            }
            return iA;
        }
        ta3 ta3Var = (ta3) list;
        int iA2 = 0;
        while (i < size) {
            iA2 += y83.a(ta3Var.e(i));
            i++;
        }
        return iA2;
    }

    public static int k(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iA = 0;
        for (int i = 0; i < size; i++) {
            iA += y83.a(((Long) list.get(i)).longValue());
        }
        return iA;
    }

    public static int l(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof ta3)) {
            int iC = 0;
            while (i < size) {
                int iIntValue = ((Integer) list.get(i)).intValue();
                iC += y83.c((iIntValue >> 31) ^ (iIntValue + iIntValue));
                i++;
            }
            return iC;
        }
        ta3 ta3Var = (ta3) list;
        int iC2 = 0;
        while (i < size) {
            int iE = ta3Var.e(i);
            iC2 += y83.c((iE >> 31) ^ (iE + iE));
            i++;
        }
        return iC2;
    }

    public static int m(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iA = 0;
        for (int i = 0; i < size; i++) {
            long jLongValue = ((Long) list.get(i)).longValue();
            iA += y83.a((jLongValue >> 63) ^ (jLongValue + jLongValue));
        }
        return iA;
    }

    public static int n(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof ta3)) {
            int iC = 0;
            while (i < size) {
                iC += y83.c(((Integer) list.get(i)).intValue());
                i++;
            }
            return iC;
        }
        ta3 ta3Var = (ta3) list;
        int iC2 = 0;
        while (i < size) {
            iC2 += y83.c(ta3Var.e(i));
            i++;
        }
        return iC2;
    }

    public static int o(List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iA = 0;
        for (int i = 0; i < size; i++) {
            iA += y83.a(((Long) list.get(i)).longValue());
        }
        return iA;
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
    public static void p(Object obj, Object obj2) {
        ra3 ra3Var = (ra3) obj;
        jd3 jd3Var = ra3Var.zzc;
        jd3 jd3Var2 = ((ra3) obj2).zzc;
        jd3 jd3Var3 = jd3.f;
        if (!jd3Var3.equals(jd3Var2)) {
            if (jd3Var3.equals(jd3Var)) {
                int i = jd3Var.a + jd3Var2.a;
                int[] iArrCopyOf = Arrays.copyOf(jd3Var.b, i);
                System.arraycopy(jd3Var2.b, 0, iArrCopyOf, jd3Var.a, jd3Var2.a);
                Object[] objArrCopyOf = Arrays.copyOf(jd3Var.c, i);
                System.arraycopy(jd3Var2.c, 0, objArrCopyOf, jd3Var.a, jd3Var2.a);
                jd3Var = new jd3(i, iArrCopyOf, objArrCopyOf, true);
            } else {
                jd3Var.getClass();
                if (!jd3Var2.equals(jd3Var3)) {
                    if (!jd3Var.e) {
                        kq0.g();
                        return;
                    }
                    int i2 = jd3Var.a + jd3Var2.a;
                    jd3Var.e(i2);
                    System.arraycopy(jd3Var2.b, 0, jd3Var.b, jd3Var.a, jd3Var2.a);
                    System.arraycopy(jd3Var2.c, 0, jd3Var.c, jd3Var.a, jd3Var2.a);
                    jd3Var.a = i2;
                }
            }
        }
        ra3Var.zzc = jd3Var;
    }

    public static void q(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = s83Var.e;
        byte[] bArr = s83Var.d;
        int i3 = 0;
        if (!z) {
            while (i3 < list.size()) {
                byte bBooleanValue = ((Boolean) list.get(i3)).booleanValue();
                s83Var.o(i << 3);
                int i4 = s83Var.f;
                int i5 = i4 + 1;
                try {
                    bArr[i4] = bBooleanValue;
                    s83Var.f = i5;
                    i3++;
                } catch (IndexOutOfBoundsException e) {
                    throw new ij1(i5, i2, 1, e);
                }
            }
            return;
        }
        s83Var.m(i, 2);
        int i6 = 0;
        for (int i7 = 0; i7 < list.size(); i7++) {
            ((Boolean) list.get(i7)).getClass();
            i6++;
        }
        s83Var.o(i6);
        while (i3 < list.size()) {
            byte bBooleanValue2 = ((Boolean) list.get(i3)).booleanValue();
            int i8 = s83Var.f;
            int i9 = i8 + 1;
            try {
                bArr[i8] = bBooleanValue2;
                s83Var.f = i9;
                i3++;
            } catch (IndexOutOfBoundsException e2) {
                throw new ij1(i9, i2, 1, e2);
            }
        }
    }

    public static void r(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.h(i, Double.doubleToRawLongBits(((Double) list.get(i2)).doubleValue()));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Double) list.get(i4)).getClass();
            i3 += 8;
        }
        s83Var.o(i3);
        while (i2 < list.size()) {
            s83Var.i(Double.doubleToRawLongBits(((Double) list.get(i2)).doubleValue()));
            i2++;
        }
    }

    public static void s(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    s83Var.j(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int iA = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iA += y83.a(((Integer) list.get(i3)).intValue());
            }
            s83Var.o(iA);
            while (i2 < list.size()) {
                s83Var.k(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                s83Var.j(i, ta3Var.e(i2));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iA2 = 0;
        for (int i4 = 0; i4 < ta3Var.c; i4++) {
            iA2 += y83.a(ta3Var.e(i4));
        }
        s83Var.o(iA2);
        while (i2 < ta3Var.c) {
            s83Var.k(ta3Var.e(i2));
            i2++;
        }
    }

    public static void t(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    s83Var.f(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int i3 = 0;
            for (int i4 = 0; i4 < list.size(); i4++) {
                ((Integer) list.get(i4)).getClass();
                i3 += 4;
            }
            s83Var.o(i3);
            while (i2 < list.size()) {
                s83Var.g(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                s83Var.f(i, ta3Var.e(i2));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i5 = 0;
        for (int i6 = 0; i6 < ta3Var.c; i6++) {
            ta3Var.e(i6);
            i5 += 4;
        }
        s83Var.o(i5);
        while (i2 < ta3Var.c) {
            s83Var.g(ta3Var.e(i2));
            i2++;
        }
    }

    public static void u(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.h(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Long) list.get(i4)).getClass();
            i3 += 8;
        }
        s83Var.o(i3);
        while (i2 < list.size()) {
            s83Var.i(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static void v(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.f(i, Float.floatToRawIntBits(((Float) list.get(i2)).floatValue()));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i3 = 0;
        for (int i4 = 0; i4 < list.size(); i4++) {
            ((Float) list.get(i4)).getClass();
            i3 += 4;
        }
        s83Var.o(i3);
        while (i2 < list.size()) {
            s83Var.g(Float.floatToRawIntBits(((Float) list.get(i2)).floatValue()));
            i2++;
        }
    }

    public static void w(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    s83Var.j(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int iA = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iA += y83.a(((Integer) list.get(i3)).intValue());
            }
            s83Var.o(iA);
            while (i2 < list.size()) {
                s83Var.k(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                s83Var.j(i, ta3Var.e(i2));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iA2 = 0;
        for (int i4 = 0; i4 < ta3Var.c; i4++) {
            iA2 += y83.a(ta3Var.e(i4));
        }
        s83Var.o(iA2);
        while (i2 < ta3Var.c) {
            s83Var.k(ta3Var.e(i2));
            i2++;
        }
    }

    public static void x(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!z) {
            while (i2 < list.size()) {
                s83Var.p(i, ((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int iA = 0;
        for (int i3 = 0; i3 < list.size(); i3++) {
            iA += y83.a(((Long) list.get(i3)).longValue());
        }
        s83Var.o(iA);
        while (i2 < list.size()) {
            s83Var.q(((Long) list.get(i2)).longValue());
            i2++;
        }
    }

    public static void y(int i, List list, qw2 qw2Var, boolean z) throws ij1 {
        if (list == null || list.isEmpty()) {
            return;
        }
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 0;
        if (!(list instanceof ta3)) {
            if (!z) {
                while (i2 < list.size()) {
                    s83Var.f(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            s83Var.m(i, 2);
            int i3 = 0;
            for (int i4 = 0; i4 < list.size(); i4++) {
                ((Integer) list.get(i4)).getClass();
                i3 += 4;
            }
            s83Var.o(i3);
            while (i2 < list.size()) {
                s83Var.g(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        ta3 ta3Var = (ta3) list;
        if (!z) {
            while (i2 < ta3Var.c) {
                s83Var.f(i, ta3Var.e(i2));
                i2++;
            }
            return;
        }
        s83Var.m(i, 2);
        int i5 = 0;
        for (int i6 = 0; i6 < ta3Var.c; i6++) {
            ta3Var.e(i6);
            i5 += 4;
        }
        s83Var.o(i5);
        while (i2 < ta3Var.c) {
            s83Var.g(ta3Var.e(i2));
            i2++;
        }
    }
}
