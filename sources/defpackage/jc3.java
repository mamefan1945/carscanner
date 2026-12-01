package defpackage;

import java.lang.reflect.Field;
import java.nio.charset.Charset;
import java.security.AccessController;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jc3 implements sc3 {
    public static final int[] j = new int[0];
    public static final Unsafe k;
    public final int[] a;
    public final Object[] b;
    public final int c;
    public final int d;
    public final w53 e;
    public final int[] f;
    public final int g;
    public final int h;
    public final wx2 i;

    static {
        Unsafe unsafe;
        try {
            unsafe = (Unsafe) AccessController.doPrivileged(new l92((byte) 2));
        } catch (Throwable unused) {
            unsafe = null;
        }
        k = unsafe;
    }

    public jc3(int[] iArr, Object[] objArr, int i, int i2, w53 w53Var, int[] iArr2, int i3, int i4, wx2 wx2Var, wx2 wx2Var2) {
        this.a = iArr;
        this.b = objArr;
        this.c = i;
        this.d = i2;
        this.f = iArr2;
        this.g = i3;
        this.h = i4;
        this.i = wx2Var;
        this.e = w53Var;
    }

    public static Field B(Class cls, String str) {
        try {
            return cls.getDeclaredField(str);
        } catch (NoSuchFieldException e) {
            Field[] declaredFields = cls.getDeclaredFields();
            for (Field field : declaredFields) {
                if (str.equals(field.getName())) {
                    return field;
                }
            }
            throw new RuntimeException("Field " + str + " for " + cls.getName() + " not found. Known fields are " + Arrays.toString(declaredFields), e);
        }
    }

    public static boolean p(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj instanceof ra3) {
            return ((ra3) obj).f();
        }
        return true;
    }

    public static int s(long j2, Object obj) {
        return ((Integer) pd3.g(j2, obj)).intValue();
    }

    public static int u(int i) {
        return (i >>> 20) & p11.ACTION_MASK;
    }

    public static long w(long j2, Object obj) {
        return ((Long) pd3.g(j2, obj)).longValue();
    }

    public final Object A(int i, int i2, Object obj) {
        sc3 sc3VarY = y(i2);
        if (!q(i, i2, obj)) {
            return sc3VarY.a();
        }
        Object object = k.getObject(obj, v(i2) & 1048575);
        if (p(object)) {
            return object;
        }
        ra3 ra3VarA = sc3VarY.a();
        if (object != null) {
            sc3VarY.i(ra3VarA, object);
        }
        return ra3VarA;
    }

    @Override // defpackage.sc3
    public final ra3 a() {
        return ((ra3) this.e).l();
    }

    /* JADX WARN: Code duplicated, block: B:28:0x006f  */
    /* JADX WARN: Code duplicated, block: B:30:0x0075  */
    /* JADX WARN: Code duplicated, block: B:44:0x0080 A[SYNTHETIC] */
    @Override // defpackage.sc3
    public final void b(Object obj) {
        if (!p(obj)) {
            return;
        }
        if (obj instanceof ra3) {
            ra3 ra3Var = (ra3) obj;
            ra3Var.e();
            ra3Var.zza = 0;
            ra3Var.o();
        }
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i >= iArr.length) {
                this.i.getClass();
                jd3 jd3Var = ((ra3) obj).zzc;
                if (jd3Var.e) {
                    jd3Var.e = false;
                    return;
                }
                return;
            }
            int iV = v(i);
            int i2 = 1048575 & iV;
            int iU = u(iV);
            long j2 = i2;
            Unsafe unsafe = k;
            if (iU != 9) {
                if (iU != 60 && iU != 68) {
                    switch (iU) {
                        case 17:
                            if (n(i, obj)) {
                                y(i).b(unsafe.getObject(obj, j2));
                            }
                            break;
                        case 18:
                        case 19:
                        case 20:
                        case 21:
                        case 22:
                        case 23:
                        case 24:
                        case 25:
                        case 26:
                        case 27:
                        case 28:
                        case 29:
                        case 30:
                        case 31:
                        case 32:
                        case 33:
                        case 34:
                        case 35:
                        case 36:
                        case 37:
                        case 38:
                        case 39:
                        case 40:
                        case 41:
                        case 42:
                        case 43:
                        case 44:
                        case 45:
                        case 46:
                        case 47:
                        case 48:
                        case 49:
                            b63 b63Var = (b63) ((ab3) pd3.g(j2, obj));
                            if (b63Var.a) {
                                b63Var.a = false;
                            }
                            break;
                        case 50:
                            Object object = unsafe.getObject(obj, j2);
                            if (object != null) {
                                ((cc3) object).a = false;
                                unsafe.putObject(obj, j2, object);
                            }
                            break;
                    }
                } else if (q(iArr[i], i, obj)) {
                    y(i).b(unsafe.getObject(obj, j2));
                }
            } else if (n(i, obj)) {
                y(i).b(unsafe.getObject(obj, j2));
            }
            i += 3;
        }
    }

    /* JADX WARN: Code duplicated, block: B:44:0x00db A[PHI: r1
  0x00db: PHI (r1v34 int) = (r1v10 int), (r1v35 int) binds: [B:85:0x01ea, B:43:0x00d9] A[DONT_GENERATE, DONT_INLINE]] */
    @Override // defpackage.sc3
    public final int c(ra3 ra3Var) {
        int i;
        long jDoubleToLongBits;
        int i2;
        int iFloatToIntBits;
        int i3;
        int i4;
        int i5 = 0;
        int i6 = 0;
        while (true) {
            int[] iArr = this.a;
            if (i5 >= iArr.length) {
                return ra3Var.zzc.hashCode() + (i6 * 53);
            }
            int iV = v(i5);
            int i7 = 1048575 & iV;
            int iU = u(iV);
            int i8 = iArr[i5];
            long j2 = i7;
            int i9 = 1237;
            int iHashCode = 37;
            switch (iU) {
                case 0:
                    i = i6 * 53;
                    jDoubleToLongBits = Double.doubleToLongBits(pd3.c.r(j2, ra3Var));
                    Charset charset = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 1:
                    i2 = i6 * 53;
                    iFloatToIntBits = Float.floatToIntBits(pd3.c.s(j2, ra3Var));
                    i6 = iFloatToIntBits + i2;
                    break;
                case 2:
                    i = i6 * 53;
                    jDoubleToLongBits = pd3.f(j2, ra3Var);
                    Charset charset2 = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 3:
                    i = i6 * 53;
                    jDoubleToLongBits = pd3.f(j2, ra3Var);
                    Charset charset3 = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 4:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 5:
                    i = i6 * 53;
                    jDoubleToLongBits = pd3.f(j2, ra3Var);
                    Charset charset4 = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 6:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 7:
                    i3 = i6 * 53;
                    boolean zX = pd3.c.x(j2, ra3Var);
                    Charset charset5 = eb3.a;
                    if (zX) {
                        i9 = 1231;
                    }
                    i6 = i9 + i3;
                    break;
                case 8:
                    i2 = i6 * 53;
                    iFloatToIntBits = ((String) pd3.g(j2, ra3Var)).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 9:
                    i4 = i6 * 53;
                    Object objG = pd3.g(j2, ra3Var);
                    if (objG != null) {
                        iHashCode = objG.hashCode();
                    }
                    i6 = i4 + iHashCode;
                    break;
                case 10:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 11:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 12:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 13:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 14:
                    i = i6 * 53;
                    jDoubleToLongBits = pd3.f(j2, ra3Var);
                    Charset charset6 = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 15:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.e(j2, ra3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 16:
                    i = i6 * 53;
                    jDoubleToLongBits = pd3.f(j2, ra3Var);
                    Charset charset7 = eb3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 17:
                    i4 = i6 * 53;
                    Object objG2 = pd3.g(j2, ra3Var);
                    if (objG2 != null) {
                        iHashCode = objG2.hashCode();
                    }
                    i6 = i4 + iHashCode;
                    break;
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                case 24:
                case 25:
                case 26:
                case 27:
                case 28:
                case 29:
                case 30:
                case 31:
                case 32:
                case 33:
                case 34:
                case 35:
                case 36:
                case 37:
                case 38:
                case 39:
                case 40:
                case 41:
                case 42:
                case 43:
                case 44:
                case 45:
                case 46:
                case 47:
                case 48:
                case 49:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 50:
                    i2 = i6 * 53;
                    iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 51:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = Double.doubleToLongBits(((Double) pd3.g(j2, ra3Var)).doubleValue());
                        Charset charset8 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 52:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = Float.floatToIntBits(((Float) pd3.g(j2, ra3Var)).floatValue());
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 53:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = w(j2, ra3Var);
                        Charset charset9 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 54:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = w(j2, ra3Var);
                        Charset charset10 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 55:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 56:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = w(j2, ra3Var);
                        Charset charset11 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 57:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 58:
                    if (q(i8, i5, ra3Var)) {
                        i3 = i6 * 53;
                        boolean zBooleanValue = ((Boolean) pd3.g(j2, ra3Var)).booleanValue();
                        Charset charset12 = eb3.a;
                        if (zBooleanValue) {
                            i9 = 1231;
                        }
                        i6 = i9 + i3;
                    }
                    break;
                case 59:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = ((String) pd3.g(j2, ra3Var)).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 60:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 61:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 62:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 63:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 64:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 65:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = w(j2, ra3Var);
                        Charset charset13 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 66:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = s(j2, ra3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 67:
                    if (q(i8, i5, ra3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = w(j2, ra3Var);
                        Charset charset14 = eb3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 68:
                    if (q(i8, i5, ra3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = pd3.g(j2, ra3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
            }
            i5 += 3;
        }
    }

    @Override // defpackage.sc3
    public final void d(Object obj, qw2 qw2Var) throws ij1 {
        int i;
        s83 s83Var = (s83) qw2Var.b;
        int i2 = 1048575;
        int i3 = 1048575;
        int i4 = 0;
        int i5 = 0;
        while (true) {
            int[] iArr = this.a;
            if (i4 >= iArr.length) {
                ((ra3) obj).zzc.d(qw2Var);
                return;
            }
            int iV = v(i4);
            int iU = u(iV);
            int i6 = iArr[i4];
            Unsafe unsafe = k;
            if (iU <= 17) {
                int i7 = iArr[i4 + 2];
                int i8 = i7 & i2;
                if (i8 != i3) {
                    i5 = i8 == i2 ? 0 : unsafe.getInt(obj, i8);
                    i3 = i8;
                }
                i = 1 << (i7 >>> 20);
            } else {
                i = 0;
            }
            long j2 = iV & i2;
            switch (iU) {
                case 0:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.h(i6, Double.doubleToRawLongBits(pd3.c.r(j2, obj)));
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 1:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.f(i6, Float.floatToRawIntBits(pd3.c.s(j2, obj)));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 2:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.p(i6, unsafe.getLong(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 3:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.p(i6, unsafe.getLong(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 4:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.j(i6, unsafe.getInt(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 5:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.h(i6, unsafe.getLong(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 6:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.f(i6, unsafe.getInt(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 7:
                    if (o(obj, i4, i3, i5, i)) {
                        byte bX = pd3.c.x(j2, obj);
                        s83Var.o(i6 << 3);
                        int i9 = s83Var.f;
                        try {
                            int i10 = i9 + 1;
                            try {
                                s83Var.d[i9] = bX;
                                s83Var.f = i10;
                            } catch (IndexOutOfBoundsException e) {
                                e = e;
                                i9 = i10;
                                throw new ij1(i9, s83Var.e, 1, e);
                            }
                        } catch (IndexOutOfBoundsException e2) {
                            e = e2;
                        }
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 8:
                    if (o(obj, i4, i3, i5, i)) {
                        Object object = unsafe.getObject(obj, j2);
                        if (object instanceof String) {
                            s83Var.l(i6, (String) object);
                        } else {
                            s83Var.e(i6, (f83) object);
                        }
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 9:
                    if (o(obj, i4, i3, i5, i)) {
                        qw2Var.d(i6, unsafe.getObject(obj, j2), y(i4));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 10:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.e(i6, (f83) unsafe.getObject(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 11:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.n(i6, unsafe.getInt(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 12:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.j(i6, unsafe.getInt(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 13:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.f(i6, unsafe.getInt(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 14:
                    if (o(obj, i4, i3, i5, i)) {
                        s83Var.h(i6, unsafe.getLong(obj, j2));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 15:
                    if (o(obj, i4, i3, i5, i)) {
                        int i11 = unsafe.getInt(obj, j2);
                        s83Var.n(i6, (i11 >> 31) ^ (i11 + i11));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 16:
                    if (o(obj, i4, i3, i5, i)) {
                        long j3 = unsafe.getLong(obj, j2);
                        s83Var.p(i6, (j3 >> 63) ^ (j3 + j3));
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 17:
                    if (o(obj, i4, i3, i5, i)) {
                        Object object2 = unsafe.getObject(obj, j2);
                        s83Var.m(i6, 3);
                        y(i4).d((w53) object2, qw2Var);
                        s83Var.m(i6, 4);
                    } else {
                        continue;
                    }
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 18:
                    vc3.r(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 19:
                    vc3.v(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 20:
                    vc3.x(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 21:
                    vc3.e(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 22:
                    vc3.w(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 23:
                    vc3.u(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 24:
                    vc3.t(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 25:
                    vc3.q(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 26:
                    int i12 = iArr[i4];
                    List list = (List) unsafe.getObject(obj, j2);
                    wx2 wx2Var = vc3.a;
                    if (list != null && !list.isEmpty()) {
                        for (int i13 = 0; i13 < list.size(); i13++) {
                            s83Var.l(i12, (String) list.get(i13));
                        }
                    }
                    break;
                case 27:
                    int i14 = iArr[i4];
                    List list2 = (List) unsafe.getObject(obj, j2);
                    sc3 sc3VarY = y(i4);
                    wx2 wx2Var2 = vc3.a;
                    if (list2 != null && !list2.isEmpty()) {
                        for (int i15 = 0; i15 < list2.size(); i15++) {
                            qw2Var.d(i14, list2.get(i15), sc3VarY);
                        }
                    }
                    break;
                case 28:
                    int i16 = iArr[i4];
                    List list3 = (List) unsafe.getObject(obj, j2);
                    wx2 wx2Var3 = vc3.a;
                    if (list3 != null && !list3.isEmpty()) {
                        for (int i17 = 0; i17 < list3.size(); i17++) {
                            s83Var.e(i16, (f83) list3.get(i17));
                        }
                    }
                    break;
                case 29:
                    vc3.d(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 30:
                    vc3.s(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 31:
                    vc3.y(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 32:
                    vc3.a(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 33:
                    vc3.b(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 34:
                    vc3.c(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, false);
                    continue;
                    i4 += 3;
                    i2 = 1048575;
                    break;
                case 35:
                    vc3.r(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 36:
                    vc3.v(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 37:
                    vc3.x(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 38:
                    vc3.e(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 39:
                    vc3.w(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 40:
                    vc3.u(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 41:
                    vc3.t(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 42:
                    vc3.q(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 43:
                    vc3.d(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 44:
                    vc3.s(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 45:
                    vc3.y(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 46:
                    vc3.a(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 47:
                    vc3.b(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 48:
                    vc3.c(iArr[i4], (List) unsafe.getObject(obj, j2), qw2Var, true);
                    break;
                case 49:
                    int i18 = iArr[i4];
                    List list4 = (List) unsafe.getObject(obj, j2);
                    sc3 sc3VarY2 = y(i4);
                    wx2 wx2Var4 = vc3.a;
                    if (list4 != null && !list4.isEmpty()) {
                        for (int i19 = 0; i19 < list4.size(); i19++) {
                            w53 w53Var = (w53) list4.get(i19);
                            s83Var.m(i18, 3);
                            sc3VarY2.d(w53Var, qw2Var);
                            s83Var.m(i18, 4);
                        }
                    }
                    break;
                case 50:
                    if (unsafe.getObject(obj, j2) != null) {
                        int i20 = i4 / 3;
                        this.b[i20 + i20].getClass();
                        ui2.a();
                        return;
                    }
                    break;
                case 51:
                    if (q(i6, i4, obj)) {
                        s83Var.h(i6, Double.doubleToRawLongBits(((Double) pd3.g(j2, obj)).doubleValue()));
                    }
                    break;
                case 52:
                    if (q(i6, i4, obj)) {
                        s83Var.f(i6, Float.floatToRawIntBits(((Float) pd3.g(j2, obj)).floatValue()));
                    }
                    break;
                case 53:
                    if (q(i6, i4, obj)) {
                        s83Var.p(i6, w(j2, obj));
                    }
                    break;
                case 54:
                    if (q(i6, i4, obj)) {
                        s83Var.p(i6, w(j2, obj));
                    }
                    break;
                case 55:
                    if (q(i6, i4, obj)) {
                        s83Var.j(i6, s(j2, obj));
                    }
                    break;
                case 56:
                    if (q(i6, i4, obj)) {
                        s83Var.h(i6, w(j2, obj));
                    }
                    break;
                case 57:
                    if (q(i6, i4, obj)) {
                        s83Var.f(i6, s(j2, obj));
                    }
                    break;
                case 58:
                    if (q(i6, i4, obj)) {
                        byte bBooleanValue = ((Boolean) pd3.g(j2, obj)).booleanValue();
                        s83Var.o(i6 << 3);
                        int i21 = s83Var.f;
                        try {
                            int i22 = i21 + 1;
                            try {
                                s83Var.d[i21] = bBooleanValue;
                                s83Var.f = i22;
                            } catch (IndexOutOfBoundsException e3) {
                                e = e3;
                                i21 = i22;
                                throw new ij1(i21, s83Var.e, 1, e);
                            }
                        } catch (IndexOutOfBoundsException e4) {
                            e = e4;
                        }
                    }
                    break;
                case 59:
                    if (q(i6, i4, obj)) {
                        Object object3 = unsafe.getObject(obj, j2);
                        if (object3 instanceof String) {
                            s83Var.l(i6, (String) object3);
                        } else {
                            s83Var.e(i6, (f83) object3);
                        }
                    }
                    break;
                case 60:
                    if (q(i6, i4, obj)) {
                        qw2Var.d(i6, unsafe.getObject(obj, j2), y(i4));
                    }
                    break;
                case 61:
                    if (q(i6, i4, obj)) {
                        s83Var.e(i6, (f83) unsafe.getObject(obj, j2));
                    }
                    break;
                case 62:
                    if (q(i6, i4, obj)) {
                        s83Var.n(i6, s(j2, obj));
                    }
                    break;
                case 63:
                    if (q(i6, i4, obj)) {
                        s83Var.j(i6, s(j2, obj));
                    }
                    break;
                case 64:
                    if (q(i6, i4, obj)) {
                        s83Var.f(i6, s(j2, obj));
                    }
                    break;
                case 65:
                    if (q(i6, i4, obj)) {
                        s83Var.h(i6, w(j2, obj));
                    }
                    break;
                case 66:
                    if (q(i6, i4, obj)) {
                        int iS = s(j2, obj);
                        s83Var.n(i6, (iS >> 31) ^ (iS + iS));
                    }
                    break;
                case 67:
                    if (q(i6, i4, obj)) {
                        long jW = w(j2, obj);
                        s83Var.p(i6, (jW >> 63) ^ (jW + jW));
                    }
                    break;
                case 68:
                    if (q(i6, i4, obj)) {
                        Object object4 = unsafe.getObject(obj, j2);
                        s83Var.m(i6, 3);
                        y(i4).d((w53) object4, qw2Var);
                        s83Var.m(i6, 4);
                    }
                    break;
            }
            i4 += 3;
            i2 = 1048575;
        }
    }

    @Override // defpackage.sc3
    public final boolean e(Object obj) {
        int i;
        int i2;
        int i3 = 0;
        int i4 = 0;
        int i5 = 1048575;
        while (i4 < this.g) {
            int i6 = this.f[i4];
            int[] iArr = this.a;
            int i7 = iArr[i6];
            int iV = v(i6);
            int i8 = iArr[i6 + 2];
            int i9 = i8 & 1048575;
            int i10 = 1 << (i8 >>> 20);
            if (i9 != i5) {
                if (i9 != 1048575) {
                    i3 = k.getInt(obj, i9);
                }
                i2 = i3;
                i = i9;
            } else {
                int i11 = i3;
                i = i5;
                i2 = i11;
            }
            if ((268435456 & iV) == 0 || o(obj, i6, i, i2, i10)) {
                int iU = u(iV);
                if (iU != 9 && iU != 17) {
                    if (iU != 27) {
                        if (iU == 60 || iU == 68) {
                            if (!q(i7, i6, obj) || y(i6).e(pd3.g(iV & 1048575, obj))) {
                            }
                        } else if (iU != 49) {
                            if (iU == 50 && !((cc3) pd3.g(iV & 1048575, obj)).isEmpty()) {
                                int i12 = i6 / 3;
                                this.b[i12 + i12].getClass();
                                ui2.a();
                                return false;
                            }
                        }
                        i4++;
                        i5 = i;
                        i3 = i2;
                    }
                    List list = (List) pd3.g(iV & 1048575, obj);
                    if (list.isEmpty()) {
                        continue;
                    } else {
                        sc3 sc3VarY = y(i6);
                        for (int i13 = 0; i13 < list.size(); i13++) {
                            if (sc3VarY.e(list.get(i13))) {
                            }
                        }
                    }
                    i4++;
                    i5 = i;
                    i3 = i2;
                } else if (!o(obj, i6, i, i2, i10) || y(i6).e(pd3.g(iV & 1048575, obj))) {
                    i4++;
                    i5 = i;
                    i3 = i2;
                }
            }
            return false;
        }
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:146:0x0365  */
    /* JADX WARN: Code duplicated, block: B:190:0x0488  */
    /* JADX WARN: Code duplicated, block: B:222:0x0579  */
    /* JADX WARN: Code duplicated, block: B:225:0x0587  */
    /* JADX WARN: Code duplicated, block: B:35:0x00b0  */
    /* JADX WARN: Code duplicated, block: B:38:0x00be  */
    @Override // defpackage.sc3
    public final int f(w53 w53Var) {
        int i;
        int iC;
        int iA;
        int iC2;
        int iG;
        int iC3;
        int iC4;
        int i2;
        int iC5;
        int i3;
        int i4;
        int iC6;
        int iC7;
        int size;
        int iO;
        int iC8;
        int iC9;
        int iC10;
        int size2;
        int iC11;
        int iC12;
        int iC13;
        int iA2;
        int iC14;
        int iG2;
        int iS;
        int iC15;
        int i5 = 1048575;
        int i6 = 1048575;
        int i7 = 0;
        int i8 = 0;
        int iA3 = 0;
        while (true) {
            int[] iArr = this.a;
            if (i7 >= iArr.length) {
                return ((ra3) w53Var).zzc.a() + iA3;
            }
            int iV = v(i7);
            int iU = u(iV);
            int i9 = iArr[i7];
            int i10 = iArr[i7 + 2];
            int i11 = i10 & i5;
            Unsafe unsafe = k;
            if (iU <= 17) {
                if (i11 != i6) {
                    i8 = i11 == i5 ? 0 : unsafe.getInt(w53Var, i11);
                    i6 = i11;
                }
                i = 1 << (i10 >>> 20);
            } else {
                i = 0;
            }
            int i12 = iV & i5;
            if (iU >= ca3.zzJ.a) {
                byte b = ca3.zzW.a;
            }
            long j2 = i12;
            switch (iU) {
                case 0:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 1:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 2:
                    if (o(w53Var, i7, i6, i8, i)) {
                        long j3 = unsafe.getLong(w53Var, j2);
                        iC = y83.c(i9 << 3);
                        iA = y83.a(j3);
                        i3 = iA + iC;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 3:
                    if (o(w53Var, i7, i6, i8, i)) {
                        long j4 = unsafe.getLong(w53Var, j2);
                        iC = y83.c(i9 << 3);
                        iA = y83.a(j4);
                        i3 = iA + iC;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 4:
                    if (o(w53Var, i7, i6, i8, i)) {
                        long j5 = unsafe.getInt(w53Var, j2);
                        iC = y83.c(i9 << 3);
                        iA = y83.a(j5);
                        i3 = iA + iC;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 5:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 6:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 7:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 1, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 8:
                    if (o(w53Var, i7, i6, i8, i)) {
                        int i13 = i9 << 3;
                        Object object = unsafe.getObject(w53Var, j2);
                        if (object instanceof f83) {
                            iC2 = y83.c(i13);
                            iG = ((f83) object).g();
                            iA3 = kr2.b(iG, iG, iC2, iA3);
                        } else {
                            iC = y83.c(i13);
                            iA = y83.b((String) object);
                            i3 = iA + iC;
                            iA3 += i3;
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 9:
                    if (o(w53Var, i7, i6, i8, i)) {
                        Object object2 = unsafe.getObject(w53Var, j2);
                        sc3 sc3VarY = y(i7);
                        wx2 wx2Var = vc3.a;
                        iC3 = y83.c(i9 << 3);
                        iC4 = ((w53) object2).c(sc3VarY);
                        iA3 = kr2.b(iC4, iC4, iC3, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 10:
                    if (o(w53Var, i7, i6, i8, i)) {
                        f83 f83Var = (f83) unsafe.getObject(w53Var, j2);
                        iC2 = y83.c(i9 << 3);
                        iG = f83Var.g();
                        iA3 = kr2.b(iG, iG, iC2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 11:
                    if (o(w53Var, i7, i6, i8, i)) {
                        i2 = unsafe.getInt(w53Var, j2);
                        iC5 = y83.c(i9 << 3);
                        iA3 = kr2.a(i2, iC5, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 12:
                    if (o(w53Var, i7, i6, i8, i)) {
                        long j6 = unsafe.getInt(w53Var, j2);
                        iC = y83.c(i9 << 3);
                        iA = y83.a(j6);
                        i3 = iA + iC;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 13:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 14:
                    if (o(w53Var, i7, i6, i8, i)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 15:
                    if (o(w53Var, i7, i6, i8, i)) {
                        int i14 = unsafe.getInt(w53Var, j2);
                        iC5 = y83.c(i9 << 3);
                        i2 = (i14 >> 31) ^ (i14 + i14);
                        iA3 = kr2.a(i2, iC5, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 16:
                    if (o(w53Var, i7, i6, i8, i)) {
                        long j7 = unsafe.getLong(w53Var, j2);
                        iC = y83.c(i9 << 3);
                        iA = y83.a((j7 >> 63) ^ (j7 + j7));
                        i3 = iA + iC;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 17:
                    if (o(w53Var, i7, i6, i8, i)) {
                        w53 w53Var2 = (w53) unsafe.getObject(w53Var, j2);
                        sc3 sc3VarY2 = y(i7);
                        wx2 wx2Var2 = vc3.a;
                        int iC16 = y83.c(i9 << 3);
                        i4 = iC16 + iC16;
                        iC6 = w53Var2.c(sc3VarY2);
                        i3 = iC6 + i4;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 18:
                    i3 = vc3.i(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 19:
                    i3 = vc3.h(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 20:
                    List list = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var3 = vc3.a;
                    if (list.size() == 0) {
                        iC7 = 0;
                    } else {
                        iC7 = (y83.c(i9 << 3) * list.size()) + vc3.k(list);
                    }
                    iA3 += iC7;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 21:
                    List list2 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var4 = vc3.a;
                    size = list2.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.o(list2);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 22:
                    List list3 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var5 = vc3.a;
                    size = list3.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.j(list3);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 23:
                    i3 = vc3.i(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 24:
                    i3 = vc3.h(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 25:
                    List list4 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var6 = vc3.a;
                    int size3 = list4.size();
                    if (size3 == 0) {
                        iC7 = 0;
                    } else {
                        iC7 = (y83.c(i9 << 3) + 1) * size3;
                    }
                    iA3 += iC7;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 26:
                    List list5 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var7 = vc3.a;
                    int size4 = list5.size();
                    if (size4 == 0) {
                        iC9 = 0;
                    } else {
                        iC9 = y83.c(i9 << 3) * size4;
                        for (int i15 = 0; i15 < size4; i15++) {
                            Object obj = list5.get(i15);
                            if (obj instanceof f83) {
                                int iG3 = ((f83) obj).g();
                                iC9 = kr2.a(iG3, iG3, iC9);
                            } else {
                                iC9 = y83.b((String) obj) + iC9;
                            }
                        }
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 27:
                    List list6 = (List) unsafe.getObject(w53Var, j2);
                    sc3 sc3VarY3 = y(i7);
                    wx2 wx2Var8 = vc3.a;
                    int size5 = list6.size();
                    if (size5 == 0) {
                        iC10 = 0;
                    } else {
                        iC10 = y83.c(i9 << 3) * size5;
                        for (int i16 = 0; i16 < size5; i16++) {
                            int iC17 = ((w53) list6.get(i16)).c(sc3VarY3);
                            iC10 = kr2.a(iC17, iC17, iC10);
                        }
                    }
                    iA3 += iC10;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 28:
                    List list7 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var9 = vc3.a;
                    int size6 = list7.size();
                    if (size6 == 0) {
                        iC9 = 0;
                    } else {
                        iC9 = y83.c(i9 << 3) * size6;
                        for (int i17 = 0; i17 < list7.size(); i17++) {
                            int iG4 = ((f83) list7.get(i17)).g();
                            iC9 = kr2.a(iG4, iG4, iC9);
                        }
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 29:
                    List list8 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var10 = vc3.a;
                    size = list8.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.n(list8);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 30:
                    List list9 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var11 = vc3.a;
                    size = list9.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.g(list9);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 31:
                    i3 = vc3.h(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 32:
                    i3 = vc3.i(i9, (List) unsafe.getObject(w53Var, j2));
                    iA3 += i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 33:
                    List list10 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var12 = vc3.a;
                    size = list10.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.l(list10);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 34:
                    List list11 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var13 = vc3.a;
                    size = list11.size();
                    if (size == 0) {
                        iC9 = 0;
                    } else {
                        iO = vc3.m(list11);
                        iC8 = y83.c(i9 << 3);
                        iC9 = (iC8 * size) + iO;
                    }
                    iA3 += iC9;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 35:
                    List list12 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var14 = vc3.a;
                    size2 = list12.size() * 8;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 36:
                    List list13 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var15 = vc3.a;
                    size2 = list13.size() * 4;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 37:
                    size2 = vc3.k((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 38:
                    size2 = vc3.o((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 39:
                    size2 = vc3.j((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 40:
                    List list14 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var16 = vc3.a;
                    size2 = list14.size() * 8;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 41:
                    List list15 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var17 = vc3.a;
                    size2 = list15.size() * 4;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 42:
                    List list16 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var18 = vc3.a;
                    size2 = list16.size();
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 43:
                    size2 = vc3.n((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 44:
                    size2 = vc3.g((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 45:
                    List list17 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var19 = vc3.a;
                    size2 = list17.size() * 4;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 46:
                    List list18 = (List) unsafe.getObject(w53Var, j2);
                    wx2 wx2Var20 = vc3.a;
                    size2 = list18.size() * 8;
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 47:
                    size2 = vc3.l((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 48:
                    size2 = vc3.m((List) unsafe.getObject(w53Var, j2));
                    if (size2 > 0) {
                        iC11 = y83.c(i9 << 3);
                        iA3 = kr2.b(size2, iC11, size2, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 49:
                    List list19 = (List) unsafe.getObject(w53Var, j2);
                    sc3 sc3VarY4 = y(i7);
                    wx2 wx2Var21 = vc3.a;
                    int size7 = list19.size();
                    if (size7 == 0) {
                        iC12 = 0;
                    } else {
                        iC12 = 0;
                        for (int i18 = 0; i18 < size7; i18++) {
                            w53 w53Var3 = (w53) list19.get(i18);
                            int iC18 = y83.c(i9 << 3);
                            iC12 += w53Var3.c(sc3VarY4) + iC18 + iC18;
                        }
                    }
                    iA3 += iC12;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 50:
                    int i19 = i7 / 3;
                    cc3 cc3Var = (cc3) unsafe.getObject(w53Var, j2);
                    if (this.b[i19 + i19] != null) {
                        ui2.a();
                        return 0;
                    }
                    if (cc3Var.isEmpty()) {
                        continue;
                    } else {
                        Iterator it = cc3Var.entrySet().iterator();
                        if (it.hasNext()) {
                            Map.Entry entry = (Map.Entry) it.next();
                            entry.getKey();
                            entry.getValue();
                            throw null;
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 51:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 52:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 53:
                    if (q(i9, i7, w53Var)) {
                        long jW = w(j2, w53Var);
                        iC13 = y83.c(i9 << 3);
                        iA2 = y83.a(jW);
                        iA3 += iA2 + iC13;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 54:
                    if (q(i9, i7, w53Var)) {
                        long jW2 = w(j2, w53Var);
                        iC13 = y83.c(i9 << 3);
                        iA2 = y83.a(jW2);
                        iA3 += iA2 + iC13;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 55:
                    if (q(i9, i7, w53Var)) {
                        long jS = s(j2, w53Var);
                        iC13 = y83.c(i9 << 3);
                        iA2 = y83.a(jS);
                        iA3 += iA2 + iC13;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 56:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 57:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 58:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 1, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 59:
                    if (q(i9, i7, w53Var)) {
                        int i20 = i9 << 3;
                        Object object3 = unsafe.getObject(w53Var, j2);
                        if (object3 instanceof f83) {
                            iC14 = y83.c(i20);
                            iG2 = ((f83) object3).g();
                            iA3 = kr2.b(iG2, iG2, iC14, iA3);
                        } else {
                            iC13 = y83.c(i20);
                            iA2 = y83.b((String) object3);
                            iA3 += iA2 + iC13;
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 60:
                    if (q(i9, i7, w53Var)) {
                        Object object4 = unsafe.getObject(w53Var, j2);
                        sc3 sc3VarY5 = y(i7);
                        wx2 wx2Var22 = vc3.a;
                        iC3 = y83.c(i9 << 3);
                        iC4 = ((w53) object4).c(sc3VarY5);
                        iA3 = kr2.b(iC4, iC4, iC3, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 61:
                    if (q(i9, i7, w53Var)) {
                        f83 f83Var2 = (f83) unsafe.getObject(w53Var, j2);
                        iC14 = y83.c(i9 << 3);
                        iG2 = f83Var2.g();
                        iA3 = kr2.b(iG2, iG2, iC14, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 62:
                    if (q(i9, i7, w53Var)) {
                        iS = s(j2, w53Var);
                        iC15 = y83.c(i9 << 3);
                        iA3 = kr2.a(iS, iC15, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 63:
                    if (q(i9, i7, w53Var)) {
                        long jS2 = s(j2, w53Var);
                        iC13 = y83.c(i9 << 3);
                        iA2 = y83.a(jS2);
                        iA3 += iA2 + iC13;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 64:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 4, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 65:
                    if (q(i9, i7, w53Var)) {
                        iA3 = kr2.a(i9 << 3, 8, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 66:
                    if (q(i9, i7, w53Var)) {
                        int iS2 = s(j2, w53Var);
                        iC15 = y83.c(i9 << 3);
                        iS = (iS2 >> 31) ^ (iS2 + iS2);
                        iA3 = kr2.a(iS, iC15, iA3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 67:
                    if (q(i9, i7, w53Var)) {
                        long jW3 = w(j2, w53Var);
                        iC13 = y83.c(i9 << 3);
                        iA2 = y83.a((jW3 >> 63) ^ (jW3 + jW3));
                        iA3 += iA2 + iC13;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 68:
                    if (q(i9, i7, w53Var)) {
                        w53 w53Var4 = (w53) unsafe.getObject(w53Var, j2);
                        sc3 sc3VarY6 = y(i7);
                        wx2 wx2Var23 = vc3.a;
                        int iC19 = y83.c(i9 << 3);
                        i4 = iC19 + iC19;
                        iC6 = w53Var4.c(sc3VarY6);
                        i3 = iC6 + i4;
                        iA3 += i3;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                default:
                    i7 += 3;
                    i5 = 1048575;
                    break;
            }
        }
    }

    @Override // defpackage.sc3
    public final boolean g(ra3 ra3Var, ra3 ra3Var2) {
        boolean zF;
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i < iArr.length) {
                int iV = v(i);
                long j2 = iV & 1048575;
                switch (u(iV)) {
                    case 0:
                        if (m(ra3Var, ra3Var2, i)) {
                            o92 o92Var = pd3.c;
                            if (Double.doubleToLongBits(o92Var.r(j2, ra3Var)) == Double.doubleToLongBits(o92Var.r(j2, ra3Var2))) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 1:
                        if (m(ra3Var, ra3Var2, i)) {
                            o92 o92Var2 = pd3.c;
                            if (Float.floatToIntBits(o92Var2.s(j2, ra3Var)) == Float.floatToIntBits(o92Var2.s(j2, ra3Var2))) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 2:
                        if (m(ra3Var, ra3Var2, i) && pd3.f(j2, ra3Var) == pd3.f(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 3:
                        if (m(ra3Var, ra3Var2, i) && pd3.f(j2, ra3Var) == pd3.f(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 4:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 5:
                        if (m(ra3Var, ra3Var2, i) && pd3.f(j2, ra3Var) == pd3.f(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 6:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 7:
                        if (m(ra3Var, ra3Var2, i)) {
                            o92 o92Var3 = pd3.c;
                            if (o92Var3.x(j2, ra3Var) == o92Var3.x(j2, ra3Var2)) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 8:
                        if (m(ra3Var, ra3Var2, i) && vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 9:
                        if (m(ra3Var, ra3Var2, i) && vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 10:
                        if (m(ra3Var, ra3Var2, i) && vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 11:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 12:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 13:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 14:
                        if (m(ra3Var, ra3Var2, i) && pd3.f(j2, ra3Var) == pd3.f(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 15:
                        if (m(ra3Var, ra3Var2, i) && pd3.e(j2, ra3Var) == pd3.e(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 16:
                        if (m(ra3Var, ra3Var2, i) && pd3.f(j2, ra3Var) == pd3.f(j2, ra3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 17:
                        if (m(ra3Var, ra3Var2, i) && vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                    case 26:
                    case 27:
                    case 28:
                    case 29:
                    case 30:
                    case 31:
                    case 32:
                    case 33:
                    case 34:
                    case 35:
                    case 36:
                    case 37:
                    case 38:
                    case 39:
                    case 40:
                    case 41:
                    case 42:
                    case 43:
                    case 44:
                    case 45:
                    case 46:
                    case 47:
                    case 48:
                    case 49:
                        zF = vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2));
                        break;
                    case 50:
                        zF = vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2));
                        break;
                    case 51:
                    case 52:
                    case 53:
                    case 54:
                    case 55:
                    case 56:
                    case 57:
                    case 58:
                    case 59:
                    case 60:
                    case 61:
                    case 62:
                    case 63:
                    case 64:
                    case 65:
                    case 66:
                    case 67:
                    case 68:
                        long j3 = iArr[i + 2] & 1048575;
                        if (pd3.e(j3, ra3Var) == pd3.e(j3, ra3Var2) && vc3.f(pd3.g(j2, ra3Var), pd3.g(j2, ra3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    default:
                        continue;
                        i += 3;
                        break;
                }
                if (zF) {
                    i += 3;
                }
            } else if (ra3Var.zzc.equals(ra3Var2.zzc)) {
                return true;
            }
        }
        return false;
    }

    @Override // defpackage.sc3
    public final void h(Object obj, byte[] bArr, int i, int i2, j63 j63Var) {
        r(obj, bArr, i, i2, 0, j63Var);
    }

    @Override // defpackage.sc3
    public final void i(Object obj, Object obj2) {
        Object obj3;
        if (!p(obj)) {
            jj1.h("Mutating immutable message: ".concat(String.valueOf(obj)));
            return;
        }
        obj2.getClass();
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i >= iArr.length) {
                vc3.p(obj, obj2);
                return;
            }
            int iV = v(i);
            int i2 = iV & 1048575;
            int iU = u(iV);
            int i3 = iArr[i];
            long j2 = i2;
            switch (iU) {
                case 0:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        o92 o92Var = pd3.c;
                        o92Var.v(obj3, j2, o92Var.r(j2, obj2));
                        l(i, obj3);
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 1:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        o92 o92Var2 = pd3.c;
                        o92Var2.w(obj3, j2, o92Var2.s(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 2:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        ((Unsafe) pd3.c.a).putLong(obj3, j2, pd3.f(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 3:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        ((Unsafe) pd3.c.a).putLong(obj3, j2, pd3.f(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 4:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 5:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        ((Unsafe) pd3.c.a).putLong(obj3, j2, pd3.f(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 6:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 7:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        o92 o92Var3 = pd3.c;
                        o92Var3.t(obj3, j2, o92Var3.x(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 8:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.i(j2, obj3, pd3.g(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 9:
                    obj3 = obj;
                    j(i, obj3, obj2);
                    continue;
                    i += 3;
                    obj = obj3;
                    break;
                case 10:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.i(j2, obj3, pd3.g(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 11:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 12:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 13:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 14:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        ((Unsafe) pd3.c.a).putLong(obj3, j2, pd3.f(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 15:
                    obj3 = obj;
                    if (n(i, obj2)) {
                        pd3.h(obj3, j2, pd3.e(j2, obj2));
                        l(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 16:
                    if (n(i, obj2)) {
                        obj3 = obj;
                        ((Unsafe) pd3.c.a).putLong(obj3, j2, pd3.f(j2, obj2));
                        l(i, obj3);
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 17:
                    j(i, obj, obj2);
                    break;
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                case 24:
                case 25:
                case 26:
                case 27:
                case 28:
                case 29:
                case 30:
                case 31:
                case 32:
                case 33:
                case 34:
                case 35:
                case 36:
                case 37:
                case 38:
                case 39:
                case 40:
                case 41:
                case 42:
                case 43:
                case 44:
                case 45:
                case 46:
                case 47:
                case 48:
                case 49:
                    ab3 ab3VarA = (ab3) pd3.g(j2, obj);
                    ab3 ab3Var = (ab3) pd3.g(j2, obj2);
                    int size = ab3VarA.size();
                    int size2 = ab3Var.size();
                    if (size > 0 && size2 > 0) {
                        if (!((b63) ab3VarA).a) {
                            ab3VarA = ab3VarA.a(size2 + size);
                        }
                        ab3VarA.addAll(ab3Var);
                    }
                    if (size > 0) {
                        ab3Var = ab3VarA;
                    }
                    pd3.i(j2, obj, ab3Var);
                    break;
                case 50:
                    wx2 wx2Var = vc3.a;
                    pd3.i(j2, obj, gy2.h(pd3.g(j2, obj), pd3.g(j2, obj2)));
                    break;
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                case 58:
                case 59:
                    if (q(i3, i, obj2)) {
                        pd3.i(j2, obj, pd3.g(j2, obj2));
                        pd3.h(obj, iArr[i + 2] & 1048575, i3);
                    }
                    break;
                case 60:
                    k(i, obj, obj2);
                    break;
                case 61:
                case 62:
                case 63:
                case 64:
                case 65:
                case 66:
                case 67:
                    if (q(i3, i, obj2)) {
                        pd3.i(j2, obj, pd3.g(j2, obj2));
                        pd3.h(obj, iArr[i + 2] & 1048575, i3);
                    }
                    break;
                case 68:
                    k(i, obj, obj2);
                    break;
            }
            obj3 = obj;
            i += 3;
            obj = obj3;
        }
    }

    public final void j(int i, Object obj, Object obj2) {
        if (n(i, obj2)) {
            long jV = v(i) & 1048575;
            Unsafe unsafe = k;
            Object object = unsafe.getObject(obj2, jV);
            if (object == null) {
                ui2.d(this.a[i], obj2);
                return;
            }
            sc3 sc3VarY = y(i);
            if (!n(i, obj)) {
                if (p(object)) {
                    ra3 ra3VarA = sc3VarY.a();
                    sc3VarY.i(ra3VarA, object);
                    unsafe.putObject(obj, jV, ra3VarA);
                } else {
                    unsafe.putObject(obj, jV, object);
                }
                l(i, obj);
                return;
            }
            Object object2 = unsafe.getObject(obj, jV);
            if (!p(object2)) {
                ra3 ra3VarA2 = sc3VarY.a();
                sc3VarY.i(ra3VarA2, object2);
                unsafe.putObject(obj, jV, ra3VarA2);
                object2 = ra3VarA2;
            }
            sc3VarY.i(object2, object);
        }
    }

    public final void k(int i, Object obj, Object obj2) {
        int[] iArr = this.a;
        int i2 = iArr[i];
        if (q(i2, i, obj2)) {
            long jV = v(i) & 1048575;
            Unsafe unsafe = k;
            Object object = unsafe.getObject(obj2, jV);
            if (object == null) {
                ui2.d(iArr[i], obj2);
                return;
            }
            sc3 sc3VarY = y(i);
            if (!q(i2, i, obj)) {
                if (p(object)) {
                    ra3 ra3VarA = sc3VarY.a();
                    sc3VarY.i(ra3VarA, object);
                    unsafe.putObject(obj, jV, ra3VarA);
                } else {
                    unsafe.putObject(obj, jV, object);
                }
                pd3.h(obj, iArr[i + 2] & 1048575, i2);
                return;
            }
            Object object2 = unsafe.getObject(obj, jV);
            if (!p(object2)) {
                ra3 ra3VarA2 = sc3VarY.a();
                sc3VarY.i(ra3VarA2, object2);
                unsafe.putObject(obj, jV, ra3VarA2);
                object2 = ra3VarA2;
            }
            sc3VarY.i(object2, object);
        }
    }

    public final void l(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j2 = 1048575 & i2;
        if (j2 == 1048575) {
            return;
        }
        pd3.h(obj, j2, (1 << (i2 >>> 20)) | pd3.e(j2, obj));
    }

    public final boolean m(ra3 ra3Var, ra3 ra3Var2, int i) {
        return n(i, ra3Var) == n(i, ra3Var2);
    }

    /* JADX WARN: Code duplicated, block: B:72:0x00f5 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:73:0x00f6 A[RETURN] */
    public final boolean n(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j2 = i2 & 1048575;
        if (j2 != 1048575) {
            if (((1 << (i2 >>> 20)) & pd3.e(j2, obj)) != 0) {
                return true;
            }
            return false;
        }
        int iV = v(i);
        long j3 = iV & 1048575;
        switch (u(iV)) {
            case 0:
                if (Double.doubleToRawLongBits(pd3.c.r(j3, obj)) != 0) {
                    return true;
                }
                return false;
            case 1:
                if (Float.floatToRawIntBits(pd3.c.s(j3, obj)) != 0) {
                    return true;
                }
                return false;
            case 2:
                if (pd3.f(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 3:
                if (pd3.f(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 4:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 5:
                if (pd3.f(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 6:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 7:
                return pd3.c.x(j3, obj);
            case 8:
                Object objG = pd3.g(j3, obj);
                if (objG instanceof String) {
                    if (((String) objG).isEmpty()) {
                        return false;
                    }
                    return true;
                }
                if (!(objG instanceof f83)) {
                    p5.g();
                    return false;
                }
                if (f83.zza.equals(objG)) {
                    return false;
                }
                return true;
            case 9:
                if (pd3.g(j3, obj) != null) {
                    return true;
                }
                return false;
            case 10:
                if (f83.zza.equals(pd3.g(j3, obj))) {
                    return false;
                }
                return true;
            case 11:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 12:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 13:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 14:
                if (pd3.f(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 15:
                if (pd3.e(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 16:
                if (pd3.f(j3, obj) != 0) {
                    return true;
                }
                return false;
            case 17:
                if (pd3.g(j3, obj) != null) {
                    return true;
                }
                return false;
            default:
                p5.g();
                return false;
        }
    }

    public final boolean o(Object obj, int i, int i2, int i3, int i4) {
        if (i2 == 1048575) {
            return n(i, obj);
        }
        return (i3 & i4) != 0;
    }

    public final boolean q(int i, int i2, Object obj) {
        return pd3.e((long) (this.a[i2 + 2] & 1048575), obj) == i;
    }

    /*  JADX ERROR: Type inference failed
        jadx.core.utils.exceptions.JadxOverflowException: Type inference error: updates count limit reached with updateSeq = 38061. Try increasing type updates limit count.
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:79)
        */
    public final int r(java.lang.Object r40, byte[] r41, int r42, int r43, int r44, defpackage.j63 r45) {
        /*
            Method dump skipped, instruction units count: 3806
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.jc3.r(java.lang.Object, byte[], int, int, int, j63):int");
    }

    public final int t(int i, int i2) {
        int[] iArr = this.a;
        int length = (iArr.length / 3) - 1;
        while (i2 <= length) {
            int i3 = (length + i2) >>> 1;
            int i4 = i3 * 3;
            int i5 = iArr[i4];
            if (i == i5) {
                return i4;
            }
            if (i < i5) {
                length = i3 - 1;
            } else {
                i2 = i3 + 1;
            }
        }
        return -1;
    }

    public final int v(int i) {
        return this.a[i + 1];
    }

    public final q53 x(int i) {
        int i2 = i / 3;
        return (q53) this.b[i2 + i2 + 1];
    }

    public final sc3 y(int i) {
        int i2 = i / 3;
        int i3 = i2 + i2;
        Object[] objArr = this.b;
        sc3 sc3Var = (sc3) objArr[i3];
        if (sc3Var != null) {
            return sc3Var;
        }
        sc3 sc3VarA = nc3.c.a((Class) objArr[i3 + 1]);
        objArr[i3] = sc3VarA;
        return sc3VarA;
    }

    public final Object z(int i, Object obj) {
        sc3 sc3VarY = y(i);
        int iV = v(i) & 1048575;
        if (!n(i, obj)) {
            return sc3VarY.a();
        }
        Object object = k.getObject(obj, iV);
        if (p(object)) {
            return object;
        }
        ra3 ra3VarA = sc3VarY.a();
        if (object != null) {
            sc3VarY.i(ra3VarA, object);
        }
        return ra3VarA;
    }
}
