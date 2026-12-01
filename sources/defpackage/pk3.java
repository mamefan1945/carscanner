package defpackage;

import java.io.IOException;
import java.lang.reflect.Field;
import java.nio.charset.Charset;
import java.security.AccessController;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pk3 implements bl3 {
    public static final int[] g = new int[0];
    public static final Unsafe h;
    public final int[] a;
    public final Object[] b;
    public final cj3 c;
    public final int[] d;
    public final int e;
    public final gy2 f;

    static {
        Unsafe unsafe;
        try {
            unsafe = (Unsafe) AccessController.doPrivileged(new l92((byte) 3));
        } catch (Throwable unused) {
            unsafe = null;
        }
        h = unsafe;
    }

    public pk3(int[] iArr, Object[] objArr, cj3 cj3Var, int[] iArr2, int i, gy2 gy2Var, gy2 gy2Var2) {
        this.a = iArr;
        this.b = objArr;
        this.d = iArr2;
        this.e = i;
        this.f = gy2Var;
        this.c = cj3Var;
    }

    public static boolean i(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj instanceof vj3) {
            return ((vj3) obj).e();
        }
        return true;
    }

    public static int k(long j, Object obj) {
        return ((Integer) il3.g(j, obj)).intValue();
    }

    public static int l(int i) {
        return (i >>> 20) & p11.ACTION_MASK;
    }

    public static long n(long j, Object obj) {
        return ((Long) il3.g(j, obj)).longValue();
    }

    public static Field p(Class cls, String str) {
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

    /* JADX WARN: Code duplicated, block: B:28:0x006f  */
    /* JADX WARN: Code duplicated, block: B:30:0x0075  */
    /* JADX WARN: Code duplicated, block: B:44:0x0080 A[SYNTHETIC] */
    @Override // defpackage.bl3
    public final void a(Object obj) {
        if (!i(obj)) {
            return;
        }
        if (obj instanceof vj3) {
            vj3 vj3Var = (vj3) obj;
            vj3Var.d();
            vj3Var.zza = 0;
            vj3Var.k();
        }
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i >= iArr.length) {
                this.f.getClass();
                gl3 gl3Var = ((vj3) obj).zzc;
                if (gl3Var.d) {
                    gl3Var.d = false;
                    return;
                }
                return;
            }
            int iM = m(i);
            int i2 = 1048575 & iM;
            int iL = l(iM);
            long j = i2;
            Unsafe unsafe = h;
            if (iL != 9) {
                if (iL != 60 && iL != 68) {
                    switch (iL) {
                        case 17:
                            if (u(i, obj)) {
                                o(i).a(unsafe.getObject(obj, j));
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
                            dj3 dj3Var = (dj3) ((yj3) il3.g(j, obj));
                            if (dj3Var.a) {
                                dj3Var.a = false;
                            }
                            break;
                        case 50:
                            Object object = unsafe.getObject(obj, j);
                            if (object != null) {
                                ((lk3) object).a = false;
                                unsafe.putObject(obj, j, object);
                            }
                            break;
                    }
                } else if (j(iArr[i], i, obj)) {
                    o(i).a(unsafe.getObject(obj, j));
                }
            } else if (u(i, obj)) {
                o(i).a(unsafe.getObject(obj, j));
            }
            i += 3;
        }
    }

    @Override // defpackage.bl3
    public final vj3 b() {
        return (vj3) ((vj3) this.c).f(4);
    }

    @Override // defpackage.bl3
    public final void c(Object obj, Object obj2) {
        Object obj3;
        if (!i(obj)) {
            jj1.h("Mutating immutable message: ".concat(String.valueOf(obj)));
            return;
        }
        obj2.getClass();
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i >= iArr.length) {
                cl3.o(obj, obj2);
                return;
            }
            int iM = m(i);
            int i2 = iM & 1048575;
            int iL = l(iM);
            int i3 = iArr[i];
            long j = i2;
            switch (iL) {
                case 0:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        o92 o92Var = il3.c;
                        o92Var.v(obj3, j, o92Var.r(j, obj2));
                        s(i, obj3);
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 1:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        o92 o92Var2 = il3.c;
                        o92Var2.w(obj3, j, o92Var2.s(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 2:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        ((Unsafe) il3.c.a).putLong(obj3, j, il3.f(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 3:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        ((Unsafe) il3.c.a).putLong(obj3, j, il3.f(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 4:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 5:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        ((Unsafe) il3.c.a).putLong(obj3, j, il3.f(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 6:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 7:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        o92 o92Var3 = il3.c;
                        o92Var3.t(obj3, j, o92Var3.x(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 8:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.i(j, obj3, il3.g(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 9:
                    obj3 = obj;
                    q(i, obj3, obj2);
                    continue;
                    i += 3;
                    obj = obj3;
                    break;
                case 10:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.i(j, obj3, il3.g(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 11:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 12:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 13:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 14:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        ((Unsafe) il3.c.a).putLong(obj3, j, il3.f(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 15:
                    obj3 = obj;
                    if (u(i, obj2)) {
                        il3.h(obj3, j, il3.e(j, obj2));
                        s(i, obj3);
                    } else {
                        continue;
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 16:
                    if (u(i, obj2)) {
                        obj3 = obj;
                        ((Unsafe) il3.c.a).putLong(obj3, j, il3.f(j, obj2));
                        s(i, obj3);
                    }
                    i += 3;
                    obj = obj3;
                    break;
                case 17:
                    q(i, obj, obj2);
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
                    yj3 yj3VarA = (yj3) il3.g(j, obj);
                    yj3 yj3Var = (yj3) il3.g(j, obj2);
                    int size = yj3VarA.size();
                    int size2 = yj3Var.size();
                    if (size > 0 && size2 > 0) {
                        if (!((dj3) yj3VarA).a) {
                            yj3VarA = yj3VarA.a(size2 + size);
                        }
                        yj3VarA.addAll(yj3Var);
                    }
                    if (size > 0) {
                        yj3Var = yj3VarA;
                    }
                    il3.i(j, obj, yj3Var);
                    break;
                case 50:
                    gy2 gy2Var = cl3.a;
                    lk3 lk3Var = (lk3) il3.g(j, obj);
                    lk3 lk3Var2 = (lk3) il3.g(j, obj2);
                    if (!lk3Var2.isEmpty()) {
                        if (!lk3Var.a) {
                            if (lk3Var.isEmpty()) {
                                lk3Var = new lk3();
                            } else {
                                lk3 lk3Var3 = new lk3(lk3Var);
                                lk3Var3.a = true;
                                lk3Var = lk3Var3;
                            }
                        }
                        lk3Var.a();
                        if (!lk3Var2.isEmpty()) {
                            lk3Var.putAll(lk3Var2);
                        }
                    }
                    il3.i(j, obj, lk3Var);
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
                    if (j(i3, i, obj2)) {
                        il3.i(j, obj, il3.g(j, obj2));
                        il3.h(obj, iArr[i + 2] & 1048575, i3);
                    }
                    break;
                case 60:
                    r(i, obj, obj2);
                    break;
                case 61:
                case 62:
                case 63:
                case 64:
                case 65:
                case 66:
                case 67:
                    if (j(i3, i, obj2)) {
                        il3.i(j, obj, il3.g(j, obj2));
                        il3.h(obj, iArr[i + 2] & 1048575, i3);
                    }
                    break;
                case 68:
                    r(i, obj, obj2);
                    break;
            }
            obj3 = obj;
            i += 3;
            obj = obj3;
        }
    }

    @Override // defpackage.bl3
    public final boolean d(vj3 vj3Var, vj3 vj3Var2) {
        boolean zE;
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i < iArr.length) {
                int iM = m(i);
                long j = iM & 1048575;
                switch (l(iM)) {
                    case 0:
                        if (t(vj3Var, vj3Var2, i)) {
                            o92 o92Var = il3.c;
                            if (Double.doubleToLongBits(o92Var.r(j, vj3Var)) == Double.doubleToLongBits(o92Var.r(j, vj3Var2))) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 1:
                        if (t(vj3Var, vj3Var2, i)) {
                            o92 o92Var2 = il3.c;
                            if (Float.floatToIntBits(o92Var2.s(j, vj3Var)) == Float.floatToIntBits(o92Var2.s(j, vj3Var2))) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 2:
                        if (t(vj3Var, vj3Var2, i) && il3.f(j, vj3Var) == il3.f(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 3:
                        if (t(vj3Var, vj3Var2, i) && il3.f(j, vj3Var) == il3.f(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 4:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 5:
                        if (t(vj3Var, vj3Var2, i) && il3.f(j, vj3Var) == il3.f(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 6:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 7:
                        if (t(vj3Var, vj3Var2, i)) {
                            o92 o92Var3 = il3.c;
                            if (o92Var3.x(j, vj3Var) == o92Var3.x(j, vj3Var2)) {
                                continue;
                                i += 3;
                            }
                        }
                        break;
                    case 8:
                        if (t(vj3Var, vj3Var2, i) && cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 9:
                        if (t(vj3Var, vj3Var2, i) && cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 10:
                        if (t(vj3Var, vj3Var2, i) && cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 11:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 12:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 13:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 14:
                        if (t(vj3Var, vj3Var2, i) && il3.f(j, vj3Var) == il3.f(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 15:
                        if (t(vj3Var, vj3Var2, i) && il3.e(j, vj3Var) == il3.e(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 16:
                        if (t(vj3Var, vj3Var2, i) && il3.f(j, vj3Var) == il3.f(j, vj3Var2)) {
                            continue;
                            i += 3;
                        }
                        break;
                    case 17:
                        if (t(vj3Var, vj3Var2, i) && cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2))) {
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
                        zE = cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2));
                        break;
                    case 50:
                        zE = cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2));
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
                        long j2 = iArr[i + 2] & 1048575;
                        if (il3.e(j2, vj3Var) == il3.e(j2, vj3Var2) && cl3.e(il3.g(j, vj3Var), il3.g(j, vj3Var2))) {
                            continue;
                            i += 3;
                        }
                        break;
                    default:
                        continue;
                        i += 3;
                        break;
                }
                if (zE) {
                    i += 3;
                }
            } else if (vj3Var.zzc.equals(vj3Var2.zzc)) {
                return true;
            }
        }
        return false;
    }

    @Override // defpackage.bl3
    public final boolean e(Object obj) {
        int i;
        int i2;
        int i3 = 0;
        int i4 = 0;
        int i5 = 1048575;
        while (i4 < this.e) {
            int i6 = this.d[i4];
            int[] iArr = this.a;
            int i7 = iArr[i6];
            int iM = m(i6);
            int i8 = iArr[i6 + 2];
            int i9 = i8 & 1048575;
            int i10 = 1 << (i8 >>> 20);
            if (i9 != i5) {
                if (i9 != 1048575) {
                    i3 = h.getInt(obj, i9);
                }
                i2 = i3;
                i = i9;
            } else {
                int i11 = i3;
                i = i5;
                i2 = i11;
            }
            if ((268435456 & iM) == 0 || v(obj, i6, i, i2, i10)) {
                int iL = l(iM);
                if (iL != 9 && iL != 17) {
                    if (iL != 27) {
                        if (iL == 60 || iL == 68) {
                            if (!j(i7, i6, obj) || o(i6).e(il3.g(iM & 1048575, obj))) {
                                i4++;
                                i5 = i;
                                i3 = i2;
                            }
                        } else if (iL != 49) {
                            if (iL != 50) {
                                continue;
                            } else {
                                lk3 lk3Var = (lk3) il3.g(iM & 1048575, obj);
                                if (lk3Var.isEmpty()) {
                                    continue;
                                } else {
                                    int i12 = i6 / 3;
                                    if (((kk3) this.b[i12 + i12]).a.zzb.a == vl3.zzi) {
                                        bl3 bl3VarA = null;
                                        for (Object obj2 : lk3Var.values()) {
                                            if (bl3VarA == null) {
                                                bl3VarA = sk3.c.a(obj2.getClass());
                                            }
                                            if (!bl3VarA.e(obj2)) {
                                            }
                                        }
                                    } else {
                                        continue;
                                    }
                                }
                            }
                            i4++;
                            i5 = i;
                            i3 = i2;
                        }
                    }
                    List list = (List) il3.g(iM & 1048575, obj);
                    if (list.isEmpty()) {
                        continue;
                    } else {
                        bl3 bl3VarO = o(i6);
                        for (int i13 = 0; i13 < list.size(); i13++) {
                            if (bl3VarO.e(list.get(i13))) {
                            }
                        }
                    }
                    i4++;
                    i5 = i;
                    i3 = i2;
                } else if (!v(obj, i6, i, i2, i10) || o(i6).e(il3.g(iM & 1048575, obj))) {
                    i4++;
                    i5 = i;
                    i3 = i2;
                }
            }
            return false;
        }
        return true;
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:125:0x034e  */
    /* JADX WARN: Code duplicated, block: B:130:0x035a  */
    /* JADX WARN: Code duplicated, block: B:131:0x036c  */
    /* JADX WARN: Code duplicated, block: B:132:0x037d  */
    /* JADX WARN: Code duplicated, block: B:134:0x0386  */
    /* JADX WARN: Code duplicated, block: B:136:0x038f  */
    /* JADX WARN: Code duplicated, block: B:137:0x039c  */
    /* JADX WARN: Code duplicated, block: B:138:0x03a8  */
    /* JADX WARN: Code duplicated, block: B:140:0x03ac  */
    /* JADX WARN: Code duplicated, block: B:142:0x03b9  */
    /* JADX WARN: Code duplicated, block: B:143:0x03c1  */
    /* JADX WARN: Code duplicated, block: B:144:0x03cc  */
    /* JADX WARN: Code duplicated, block: B:145:0x03d3  */
    /* JADX WARN: Code duplicated, block: B:147:0x03d7  */
    /* JADX WARN: Code duplicated, block: B:148:0x03e2  */
    /* JADX WARN: Code duplicated, block: B:149:0x03e9  */
    /* JADX WARN: Code duplicated, block: B:150:0x03f1  */
    /* JADX WARN: Code duplicated, block: B:151:0x03f7  */
    /* JADX WARN: Code duplicated, block: B:152:0x03fd  */
    /* JADX WARN: Code duplicated, block: B:153:0x0409  */
    /* JADX WARN: Code duplicated, block: B:154:0x0414  */
    /* JADX WARN: Code duplicated, block: B:155:0x041f  */
    /* JADX WARN: Code duplicated, block: B:156:0x0426  */
    /* JADX WARN: Code duplicated, block: B:212:0x0623 A[PHI: r17 r23 r24
  0x0623: PHI (r17v37 int) = (r17v23 int), (r17v24 int), (r17v29 int), (r17v31 int), (r17v32 int), (r17v33 int), (r17v36 int), (r17v38 int) binds: [B:267:0x07e9, B:263:0x07c7, B:246:0x073f, B:232:0x06cf, B:228:0x06ad, B:224:0x068d, B:217:0x0647, B:211:0x0621] A[DONT_GENERATE, DONT_INLINE]
  0x0623: PHI (r23v21 int) = (r23v3 int), (r23v4 int), (r23v10 int), (r23v12 int), (r23v13 int), (r23v14 int), (r23v18 int), (r23v22 int) binds: [B:267:0x07e9, B:263:0x07c7, B:246:0x073f, B:232:0x06cf, B:228:0x06ad, B:224:0x068d, B:217:0x0647, B:211:0x0621] A[DONT_GENERATE, DONT_INLINE]
  0x0623: PHI (r24v20 int) = (r24v3 int), (r24v4 int), (r24v10 int), (r24v12 int), (r24v13 int), (r24v14 int), (r24v17 int), (r24v21 int) binds: [B:267:0x07e9, B:263:0x07c7, B:246:0x073f, B:232:0x06cf, B:228:0x06ad, B:224:0x068d, B:217:0x0647, B:211:0x0621] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:257:0x0782 A[PHI: r17 r23 r24
  0x0782: PHI (r17v27 int) = (r17v22 int), (r17v28 int) binds: [B:271:0x080b, B:256:0x0780] A[DONT_GENERATE, DONT_INLINE]
  0x0782: PHI (r23v8 int) = (r23v2 int), (r23v9 int) binds: [B:271:0x080b, B:256:0x0780] A[DONT_GENERATE, DONT_INLINE]
  0x0782: PHI (r24v8 int) = (r24v2 int), (r24v9 int) binds: [B:271:0x080b, B:256:0x0780] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:319:0x0973  */
    /* JADX WARN: Code duplicated, block: B:322:0x0980  */
    /* JADX WARN: Code duplicated, block: B:347:0x0356 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:34:0x00ae  */
    /* JADX WARN: Code duplicated, block: B:37:0x00bb  */
    @Override // defpackage.bl3
    public final int f(cj3 cj3Var) {
        int i;
        int i2;
        int iB;
        int iC;
        int i3;
        int i4;
        int iB2;
        int iF;
        int i5;
        int iB3;
        int iB4;
        int iH;
        int i6;
        int i7;
        int i8;
        int iB5;
        int i9;
        int size;
        int iN;
        int iB6;
        int iB7;
        int iB8;
        int size2;
        int iB9;
        int iB10;
        int iE;
        int iC2;
        int iF2;
        int iB11;
        int iB12;
        int i10;
        int iB13;
        int iC3;
        int iF3;
        int iB14;
        int iB15;
        int iC4;
        int iB16;
        int iF4;
        int iK;
        int iB17;
        int i11 = 1048575;
        int i12 = 1048575;
        int i13 = 0;
        int i14 = 0;
        int iE2 = 0;
        while (true) {
            int[] iArr = this.a;
            if (i13 >= iArr.length) {
                gl3 gl3Var = ((vj3) cj3Var).zzc;
                int i15 = gl3Var.c;
                if (i15 == -1) {
                    gl3Var.c = 0;
                    i = 0;
                } else {
                    i = i15;
                }
                return i + iE2;
            }
            int iM = m(i13);
            int iL = l(iM);
            int i16 = iArr[i13];
            int i17 = iArr[i13 + 2];
            int i18 = i17 & i11;
            int i19 = 1;
            Unsafe unsafe = h;
            if (iL <= 17) {
                if (i18 != i12) {
                    i14 = i18 == i11 ? 0 : unsafe.getInt(cj3Var, i18);
                    i12 = i18;
                }
                i2 = 1 << (i17 >>> 20);
            } else {
                i2 = 0;
            }
            int i20 = iM & i11;
            if (iL >= tj3.zzJ.a) {
                byte b = tj3.zzW.a;
            }
            long j = i20;
            int i21 = 4;
            int i22 = 8;
            switch (iL) {
                case 0:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 8;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 1:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 4;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 2:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        long j2 = unsafe.getLong(cj3Var, j);
                        iB = jj3.b(i16 << 3);
                        iC = jj3.c(j2);
                        iB4 = iC + iB;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 3:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        long j3 = unsafe.getLong(cj3Var, j);
                        iB = jj3.b(i16 << 3);
                        iC = jj3.c(j3);
                        iB4 = iC + iB;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 4:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        long j4 = unsafe.getInt(cj3Var, j);
                        iB = jj3.b(i16 << 3);
                        iC = jj3.c(j4);
                        iB4 = iC + iB;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 5:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 8;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 6:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 4;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 7:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 1;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 8:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        int i23 = i16 << 3;
                        Object object = unsafe.getObject(cj3Var, j);
                        if (object instanceof hj3) {
                            iB2 = jj3.b(i23);
                            iF = ((hj3) object).f();
                            iE2 = kr2.e(iF, iF, iB2, iE2);
                        } else {
                            iB = jj3.b(i23);
                            iC = jj3.a((String) object);
                            iB4 = iC + iB;
                            iE2 += iB4;
                        }
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 9:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        Object object2 = unsafe.getObject(cj3Var, j);
                        bl3 bl3VarO = o(i13);
                        gy2 gy2Var = cl3.a;
                        int iB18 = jj3.b(i16 << 3);
                        int iB19 = ((cj3) object2).b(bl3VarO);
                        iE2 = kr2.e(iB19, iB19, iB18, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 10:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        hj3 hj3Var = (hj3) unsafe.getObject(cj3Var, j);
                        iB2 = jj3.b(i16 << 3);
                        iF = hj3Var.f();
                        iE2 = kr2.e(iF, iF, iB2, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 11:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i5 = unsafe.getInt(cj3Var, j);
                        iB3 = jj3.b(i16 << 3);
                        iE2 = kr2.d(i5, iB3, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 12:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        long j5 = unsafe.getInt(cj3Var, j);
                        iB = jj3.b(i16 << 3);
                        iC = jj3.c(j5);
                        iB4 = iC + iB;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 13:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 4;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 14:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        i3 = i16 << 3;
                        i4 = 8;
                        iE2 = kr2.d(i3, i4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 15:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        int i24 = unsafe.getInt(cj3Var, j);
                        iB3 = jj3.b(i16 << 3);
                        i5 = (i24 >> 31) ^ (i24 + i24);
                        iE2 = kr2.d(i5, iB3, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 16:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        long j6 = unsafe.getLong(cj3Var, j);
                        iB = jj3.b(i16 << 3);
                        iC = jj3.c((j6 >> 63) ^ (j6 + j6));
                        iB4 = iC + iB;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 17:
                    if (v(cj3Var, i13, i12, i14, i2)) {
                        cj3 cj3Var2 = (cj3) unsafe.getObject(cj3Var, j);
                        bl3 bl3VarO2 = o(i13);
                        gy2 gy2Var2 = cl3.a;
                        int iB20 = jj3.b(i16 << 3);
                        iB4 = cj3Var2.b(bl3VarO2) + iB20 + iB20;
                        iE2 += iB4;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 18:
                    iH = cl3.h(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 19:
                    iH = cl3.g(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 20:
                    i6 = i12;
                    i7 = i14;
                    i8 = 0;
                    List list = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var3 = cl3.a;
                    if (list.size() == 0) {
                        iB5 = i8;
                    } else {
                        iB5 = (jj3.b(i16 << 3) * list.size()) + cl3.j(list);
                    }
                    iE2 += iB5;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 21:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list2 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var4 = cl3.a;
                    size = list2.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.n(list2);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 22:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list3 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var5 = cl3.a;
                    size = list3.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.i(list3);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 23:
                    iH = cl3.h(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 24:
                    iH = cl3.g(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 25:
                    i6 = i12;
                    i7 = i14;
                    i8 = 0;
                    List list4 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var6 = cl3.a;
                    int size3 = list4.size();
                    if (size3 == 0) {
                        iB5 = i8;
                    } else {
                        iB5 = (jj3.b(i16 << 3) + 1) * size3;
                    }
                    iE2 += iB5;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 26:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list5 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var7 = cl3.a;
                    int size4 = list5.size();
                    if (size4 == 0) {
                        iB7 = i9;
                    } else {
                        iB7 = jj3.b(i16 << 3) * size4;
                        for (int i25 = 0; i25 < size4; i25++) {
                            Object obj = list5.get(i25);
                            if (obj instanceof hj3) {
                                int iF5 = ((hj3) obj).f();
                                iB7 = kr2.d(iF5, iF5, iB7);
                            } else {
                                iB7 = jj3.a((String) obj) + iB7;
                            }
                        }
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 27:
                    i6 = i12;
                    i7 = i14;
                    List list6 = (List) unsafe.getObject(cj3Var, j);
                    bl3 bl3VarO3 = o(i13);
                    gy2 gy2Var8 = cl3.a;
                    int size5 = list6.size();
                    if (size5 == 0) {
                        iB8 = 0;
                    } else {
                        iB8 = jj3.b(i16 << 3) * size5;
                        for (int i26 = 0; i26 < size5; i26++) {
                            int iB21 = ((cj3) list6.get(i26)).b(bl3VarO3);
                            iB8 = kr2.d(iB21, iB21, iB8);
                        }
                    }
                    iE2 += iB8;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 28:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list7 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var9 = cl3.a;
                    int size6 = list7.size();
                    if (size6 == 0) {
                        iB7 = i9;
                    } else {
                        iB7 = jj3.b(i16 << 3) * size6;
                        for (int i27 = 0; i27 < list7.size(); i27++) {
                            int iF6 = ((hj3) list7.get(i27)).f();
                            iB7 = kr2.d(iF6, iF6, iB7);
                        }
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 29:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list8 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var10 = cl3.a;
                    size = list8.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.m(list8);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 30:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list9 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var11 = cl3.a;
                    size = list9.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.f(list9);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 31:
                    iH = cl3.g(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 32:
                    iH = cl3.h(i16, (List) unsafe.getObject(cj3Var, j));
                    iE2 += iH;
                    i12 = i12;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 33:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list10 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var12 = cl3.a;
                    size = list10.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.k(list10);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 34:
                    i6 = i12;
                    i7 = i14;
                    i9 = 0;
                    List list11 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var13 = cl3.a;
                    size = list11.size();
                    if (size == 0) {
                        iB7 = i9;
                    } else {
                        iN = cl3.l(list11);
                        iB6 = jj3.b(i16 << 3);
                        iB7 = (iB6 * size) + iN;
                    }
                    iE2 += iB7;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 35:
                    i6 = i12;
                    i7 = i14;
                    List list12 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var14 = cl3.a;
                    size2 = list12.size() * 8;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 36:
                    i6 = i12;
                    i7 = i14;
                    List list13 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var15 = cl3.a;
                    size2 = list13.size() * 4;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 37:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.j((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 38:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.n((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 39:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.i((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 40:
                    i6 = i12;
                    i7 = i14;
                    List list14 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var16 = cl3.a;
                    size2 = list14.size() * 8;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 41:
                    i6 = i12;
                    i7 = i14;
                    List list15 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var17 = cl3.a;
                    size2 = list15.size() * 4;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 42:
                    i6 = i12;
                    i7 = i14;
                    List list16 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var18 = cl3.a;
                    size2 = list16.size();
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 43:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.m((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 44:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.f((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 45:
                    i6 = i12;
                    i7 = i14;
                    List list17 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var19 = cl3.a;
                    size2 = list17.size() * 4;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 46:
                    i6 = i12;
                    i7 = i14;
                    List list18 = (List) unsafe.getObject(cj3Var, j);
                    gy2 gy2Var20 = cl3.a;
                    size2 = list18.size() * 8;
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 47:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.k((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 48:
                    i6 = i12;
                    i7 = i14;
                    size2 = cl3.l((List) unsafe.getObject(cj3Var, j));
                    if (size2 > 0) {
                        iB9 = jj3.b(i16 << 3);
                        iE2 = kr2.e(size2, iB9, size2, iE2);
                    }
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 49:
                    i6 = i12;
                    i7 = i14;
                    List list19 = (List) unsafe.getObject(cj3Var, j);
                    bl3 bl3VarO4 = o(i13);
                    gy2 gy2Var21 = cl3.a;
                    int size7 = list19.size();
                    if (size7 == 0) {
                        iB10 = 0;
                    } else {
                        iB10 = 0;
                        for (int i28 = 0; i28 < size7; i28++) {
                            cj3 cj3Var3 = (cj3) list19.get(i28);
                            int iB22 = jj3.b(i16 << 3);
                            iB10 += cj3Var3.b(bl3VarO4) + iB22 + iB22;
                        }
                    }
                    iE2 += iB10;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 50:
                    int i29 = i13 / 3;
                    lk3 lk3Var = (lk3) unsafe.getObject(cj3Var, j);
                    kk3 kk3Var = (kk3) this.b[i29 + i29];
                    if (lk3Var.isEmpty()) {
                        iE = 0;
                    } else {
                        iE = 0;
                        for (Map.Entry entry : lk3Var.entrySet()) {
                            Object key = entry.getKey();
                            Object value = entry.getValue();
                            jk3 jk3Var = kk3Var.a;
                            int i30 = i19;
                            int iB23 = jj3.b(i16 << 3);
                            int i31 = i21;
                            ll3 ll3Var = jk3Var.zza;
                            ll3 ll3Var2 = jk3Var.zzb;
                            int i32 = sj3.c;
                            int iB24 = jj3.b(i22);
                            int i33 = i22;
                            ll3 ll3Var3 = ll3.zzj;
                            if (ll3Var == ll3Var3) {
                                iB24 += iB24;
                            }
                            vl3 vl3Var = vl3.zza;
                            switch (ll3Var.ordinal()) {
                                case 0:
                                    ((Double) key).getClass();
                                    iC2 = i33;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i34 = iC3 + iB13 + i10;
                                            iE = kr2.e(i34, i34, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i35 = iC3 + iB13 + i10;
                                            iE = kr2.e(i35, i35, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i36 = iC3 + iB13 + i10;
                                            iE = kr2.e(i36, i36, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i37 = iC3 + iB13 + i10;
                                            iE = kr2.e(i37, i37, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i38 = iC3 + iB13 + i10;
                                            iE = kr2.e(i38, i38, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i39 = iC3 + iB13 + i10;
                                            iE = kr2.e(i39, i39, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i310 = iC3 + iB13 + i10;
                                            iE = kr2.e(i310, i310, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311, i311, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i312 = iC3 + iB13 + i10;
                                            iE = kr2.e(i312, i312, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i313 = iC3 + iB13 + i10;
                                            iE = kr2.e(i313, i313, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i314 = iC3 + iB13 + i10;
                                            iE = kr2.e(i314, i314, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i315 = iC3 + iB13 + i10;
                                            iE = kr2.e(i315, i315, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i316 = iC3 + iB13 + i10;
                                            iE = kr2.e(i316, i316, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i317 = iC3 + iB13 + i10;
                                            iE = kr2.e(i317, i317, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i318 = iC3 + iB13 + i10;
                                            iE = kr2.e(i318, i318, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i319 = iC3 + iB13 + i10;
                                            iE = kr2.e(i319, i319, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue >> 31) ^ (iIntValue + iIntValue));
                                            int i3110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3110, i3110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue + jLongValue) ^ (jLongValue >> 63));
                                            int i3111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111, i3111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 1:
                                    ((Float) key).getClass();
                                    iC2 = i31;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3112, i3112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3113, i3113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3114, i3114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3115, i3115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3116, i3116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3117, i3117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3118, i3118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3119, i3119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31110, i31110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111, i31111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31112, i31112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31113, i31113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i31114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31114, i31114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31115, i31115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31116, i31116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31117, i31117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue2 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue2 >> 31) ^ (iIntValue2 + iIntValue2));
                                            int i31118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31118, i31118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue2 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue2 + jLongValue2) ^ (jLongValue2 >> 63));
                                            int i31119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31119, i31119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 2:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = jj3.c(((Long) key).longValue());
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311110, i311110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111, i311111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311112, i311112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311113, i311113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311114, i311114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311115, i311115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311116, i311116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311117, i311117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311118, i311118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311119, i311119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111110, i3111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111, i3111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111112, i3111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111113, i3111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111114, i3111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111115, i3111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue3 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue3 >> 31) ^ (iIntValue3 + iIntValue3));
                                            int i3111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111116, i3111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue3 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue3 + jLongValue3) ^ (jLongValue3 >> 63));
                                            int i3111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111117, i3111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 3:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = jj3.c(((Long) key).longValue());
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111118, i3111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111119, i3111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111110, i31111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111, i31111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111112, i31111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111113, i31111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111114, i31111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i31111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111115, i31111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111116, i31111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111117, i31111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111118, i31111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111119, i31111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111110, i311111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111, i311111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111112, i311111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111113, i311111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue4 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue4 >> 31) ^ (iIntValue4 + iIntValue4));
                                            int i311111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111114, i311111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue4 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue4 + jLongValue4) ^ (jLongValue4 >> 63));
                                            int i311111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111115, i311111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 4:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = jj3.c(((Integer) key).intValue());
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111116, i311111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111117, i311111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111118, i311111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111119, i311111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111110, i3111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111, i3111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111112, i3111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111113, i3111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i3111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111114, i3111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i3111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111115, i3111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111116, i3111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111117, i3111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111118, i3111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111119, i3111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111110, i31111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111, i31111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue5 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue5 >> 31) ^ (iIntValue5 + iIntValue5));
                                            int i31111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111112, i31111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue5 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue5 + jLongValue5) ^ (jLongValue5 >> 63));
                                            int i31111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111113, i31111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 5:
                                    ((Long) key).getClass();
                                    iC2 = i33;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i31111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111114, i31111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i31111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111115, i31111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111116, i31111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111117, i31111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111118, i31111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111119, i31111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111110, i311111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111, i311111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111112, i311111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111113, i311111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i311111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111114, i311111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i311111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111115, i311111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111116, i311111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111117, i311111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111118, i311111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111119, i311111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue6 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue6 >> 31) ^ (iIntValue6 + iIntValue6));
                                            int i3111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111110, i3111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue6 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue6 + jLongValue6) ^ (jLongValue6 >> 63));
                                            int i3111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111, i3111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 6:
                                    ((Integer) key).getClass();
                                    iC2 = i31;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111112, i3111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111113, i3111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111114, i3111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111115, i3111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111116, i3111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111117, i3111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111118, i3111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111119, i3111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111110, i31111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111, i31111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111112, i31111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111113, i31111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i31111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111114, i31111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111115, i31111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111116, i31111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111117, i31111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue7 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue7 >> 31) ^ (iIntValue7 + iIntValue7));
                                            int i31111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111118, i31111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue7 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue7 + jLongValue7) ^ (jLongValue7 >> 63));
                                            int i31111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111119, i31111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 7:
                                    i12 = i12;
                                    i14 = i14;
                                    ((Boolean) key).getClass();
                                    iC2 = i30;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111110, i311111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111, i311111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111112, i311111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111113, i311111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111114, i311111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111115, i311111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111116, i311111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111117, i311111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111118, i311111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111119, i311111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111110, i3111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111, i3111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111112, i3111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111113, i3111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111114, i3111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111115, i3111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue8 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue8 >> 31) ^ (iIntValue8 + iIntValue8));
                                            int i3111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111116, i3111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue8 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue8 + jLongValue8) ^ (jLongValue8 >> 63));
                                            int i3111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111117, i3111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 8:
                                    i12 = i12;
                                    i14 = i14;
                                    if (key instanceof hj3) {
                                        iF2 = ((hj3) key).f();
                                        iB11 = jj3.b(iF2);
                                        iC2 = iF2 + iB11;
                                    } else {
                                        iC2 = jj3.a((String) key);
                                    }
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111118, i3111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111119, i3111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111110, i31111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111, i31111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111112, i31111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111113, i31111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111114, i31111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i31111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111115, i31111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111116, i31111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111117, i31111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111118, i31111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111119, i31111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111110, i311111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111, i311111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111112, i311111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111113, i311111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue9 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue9 >> 31) ^ (iIntValue9 + iIntValue9));
                                            int i311111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111114, i311111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue9 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue9 + jLongValue9) ^ (jLongValue9 >> 63));
                                            int i311111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111115, i311111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 9:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = ((cj3) key).c();
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111116, i311111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111117, i311111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111118, i311111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111119, i311111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111110, i3111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111, i3111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111112, i3111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111113, i3111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i3111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111114, i3111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i3111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111115, i3111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111116, i3111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111117, i3111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111118, i3111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111119, i3111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111110, i31111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111, i31111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue10 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue10 >> 31) ^ (iIntValue10 + iIntValue10));
                                            int i31111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111112, i31111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue10 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue10 + jLongValue10) ^ (jLongValue10 >> 63));
                                            int i31111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111113, i31111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 10:
                                    i12 = i12;
                                    i14 = i14;
                                    iF2 = ((cj3) key).c();
                                    iB11 = jj3.b(iF2);
                                    iC2 = iF2 + iB11;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111114, i31111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111115, i31111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111116, i31111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111117, i31111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111118, i31111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111119, i31111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111110, i311111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111, i311111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111112, i311111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111113, i311111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i311111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111114, i311111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i311111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111115, i311111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111116, i311111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111117, i311111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111118, i311111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111119, i311111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue11 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue11 >> 31) ^ (iIntValue11 + iIntValue11));
                                            int i3111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111110, i3111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue11 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue11 + jLongValue11) ^ (jLongValue11 >> 63));
                                            int i3111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111, i3111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 11:
                                    i12 = i12;
                                    i14 = i14;
                                    if (key instanceof hj3) {
                                        iF2 = ((hj3) key).f();
                                        iB11 = jj3.b(iF2);
                                    } else {
                                        iF2 = ((byte[]) key).length;
                                        iB11 = jj3.b(iF2);
                                    }
                                    iC2 = iF2 + iB11;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111112, i3111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111113, i3111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111114, i3111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111115, i3111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111116, i3111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111117, i3111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111118, i3111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111119, i3111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111110, i31111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111, i31111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111112, i31111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111113, i31111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i31111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111114, i31111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111115, i31111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111116, i31111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111117, i31111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue12 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue12 >> 31) ^ (iIntValue12 + iIntValue12));
                                            int i31111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111118, i31111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue12 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue12 + jLongValue12) ^ (jLongValue12 >> 63));
                                            int i31111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111119, i31111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 12:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = jj3.b(((Integer) key).intValue());
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111110, i311111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111, i311111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111112, i311111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111113, i311111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111114, i311111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111115, i311111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111116, i311111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111117, i311111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111118, i311111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111119, i311111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111110, i3111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111, i3111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111112, i3111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111113, i3111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111114, i3111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111115, i3111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue13 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue13 >> 31) ^ (iIntValue13 + iIntValue13));
                                            int i3111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111116, i3111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue13 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue13 + jLongValue13) ^ (jLongValue13 >> 63));
                                            int i3111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111117, i3111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 13:
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = jj3.c(((Integer) key).intValue());
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111118, i3111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111119, i3111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111110, i31111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111, i31111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111112, i31111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111113, i31111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111114, i31111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i31111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111115, i31111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111116, i31111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111117, i31111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111118, i31111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111119, i31111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111110, i311111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111, i311111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111112, i311111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111113, i311111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue14 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue14 >> 31) ^ (iIntValue14 + iIntValue14));
                                            int i311111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111114, i311111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue14 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue14 + jLongValue14) ^ (jLongValue14 >> 63));
                                            int i311111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111115, i311111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 14:
                                    ((Integer) key).getClass();
                                    iC2 = i31;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111116, i311111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111117, i311111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111118, i311111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111119, i311111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111110, i3111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111, i3111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111112, i3111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111113, i3111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i3111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111114, i3111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i3111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111115, i3111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111116, i3111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111117, i3111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111118, i3111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111119, i3111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111110, i31111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111, i31111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue15 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue15 >> 31) ^ (iIntValue15 + iIntValue15));
                                            int i31111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111112, i31111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue15 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue15 + jLongValue15) ^ (jLongValue15 >> 63));
                                            int i31111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111113, i31111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 15:
                                    ((Long) key).getClass();
                                    iC2 = i33;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111114, i31111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111115, i31111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111116, i31111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i31111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111117, i31111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111118, i31111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111119, i31111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111110, i311111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111, i311111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111112, i311111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111113, i311111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i311111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111114, i311111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i311111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111115, i311111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i311111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111116, i311111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111117, i311111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111118, i311111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111119, i311111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue16 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue16 >> 31) ^ (iIntValue16 + iIntValue16));
                                            int i3111111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111110, i3111111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue16 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue16 + jLongValue16) ^ (jLongValue16 >> 63));
                                            int i3111111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111, i3111111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 16:
                                    int iIntValue17 = ((Integer) key).intValue();
                                    iB12 = jj3.b((iIntValue17 >> 31) ^ (iIntValue17 + iIntValue17));
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = iB12;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111112, i3111111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111113, i3111111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111114, i3111111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i3111111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111115, i3111111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111116, i3111111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111117, i3111111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111118, i3111111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i3111111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111119, i3111111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i31111111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111110, i31111111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i31111111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111111, i31111111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111112, i31111111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i31111111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111113, i31111111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i31111111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111114, i31111111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i31111111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111115, i31111111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i31111111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111116, i31111111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i31111111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111117, i31111111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue18 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue18 >> 31) ^ (iIntValue18 + iIntValue18));
                                            int i31111111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111118, i31111111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue17 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue17 + jLongValue17) ^ (jLongValue17 >> 63));
                                            int i31111111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i31111111111111111111111111111119, i31111111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                case 17:
                                    long jLongValue18 = ((Long) key).longValue();
                                    iB12 = jj3.c((jLongValue18 + jLongValue18) ^ (jLongValue18 >> 63));
                                    i12 = i12;
                                    i14 = i14;
                                    iC2 = iB12;
                                    i10 = iC2 + iB24;
                                    iB13 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB13 += iB13;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111110, i311111111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111111, i311111111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 2:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111112, i311111111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 3:
                                            iC3 = jj3.c(((Long) value).longValue());
                                            int i311111111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111113, i311111111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 4:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i311111111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111114, i311111111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i311111111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111115, i311111111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i311111111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111116, i311111111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC3 = i30;
                                            int i311111111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111117, i311111111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                                iC3 = iF3 + iB14;
                                            } else {
                                                iC3 = jj3.a((String) value);
                                            }
                                            int i311111111111111111111111111111118 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111118, i311111111111111111111111111111118, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 9:
                                            iC3 = ((cj3) value).c();
                                            int i311111111111111111111111111111119 = iC3 + iB13 + i10;
                                            iE = kr2.e(i311111111111111111111111111111119, i311111111111111111111111111111119, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 10:
                                            iF3 = ((cj3) value).c();
                                            iB14 = jj3.b(iF3);
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111111111111110 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111110, i3111111111111111111111111111111110, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF3 = ((hj3) value).f();
                                                iB14 = jj3.b(iF3);
                                            } else {
                                                iF3 = ((byte[]) value).length;
                                                iB14 = jj3.b(iF3);
                                            }
                                            iC3 = iF3 + iB14;
                                            int i3111111111111111111111111111111111 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111111, i3111111111111111111111111111111111, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 12:
                                            iC3 = jj3.b(((Integer) value).intValue());
                                            int i3111111111111111111111111111111112 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111112, i3111111111111111111111111111111112, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 13:
                                            iC3 = jj3.c(((Integer) value).intValue());
                                            int i3111111111111111111111111111111113 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111113, i3111111111111111111111111111111113, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC3 = i31;
                                            int i3111111111111111111111111111111114 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111114, i3111111111111111111111111111111114, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC3 = i33;
                                            int i3111111111111111111111111111111115 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111115, i3111111111111111111111111111111115, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 16:
                                            int iIntValue19 = ((Integer) value).intValue();
                                            iC3 = jj3.b((iIntValue19 >> 31) ^ (iIntValue19 + iIntValue19));
                                            int i3111111111111111111111111111111116 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111116, i3111111111111111111111111111111116, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        case 17:
                                            long jLongValue19 = ((Long) value).longValue();
                                            iC3 = jj3.c((jLongValue19 + jLongValue19) ^ (jLongValue19 >> 63));
                                            int i3111111111111111111111111111111117 = iC3 + iB13 + i10;
                                            iE = kr2.e(i3111111111111111111111111111111117, i3111111111111111111111111111111117, iB23, iE);
                                            i21 = i31;
                                            i19 = i30;
                                            i22 = i33;
                                            i12 = i12;
                                            i14 = i14;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            return 0;
                                    }
                                    break;
                                default:
                                    t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                    return 0;
                            }
                        }
                    }
                    i6 = i12;
                    i7 = i14;
                    iE2 += iE;
                    i12 = i6;
                    i14 = i7;
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 51:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 8, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 52:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 53:
                    if (j(i16, i13, cj3Var)) {
                        long jN = n(j, cj3Var);
                        iB15 = jj3.b(i16 << 3);
                        iC4 = jj3.c(jN);
                        iE2 += iC4 + iB15;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 54:
                    if (j(i16, i13, cj3Var)) {
                        long jN2 = n(j, cj3Var);
                        iB15 = jj3.b(i16 << 3);
                        iC4 = jj3.c(jN2);
                        iE2 += iC4 + iB15;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 55:
                    if (j(i16, i13, cj3Var)) {
                        long jK = k(j, cj3Var);
                        iB15 = jj3.b(i16 << 3);
                        iC4 = jj3.c(jK);
                        iE2 += iC4 + iB15;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 56:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 8, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 57:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 58:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 1, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 59:
                    if (j(i16, i13, cj3Var)) {
                        int i40 = i16 << 3;
                        Object object3 = unsafe.getObject(cj3Var, j);
                        if (object3 instanceof hj3) {
                            iB16 = jj3.b(i40);
                            iF4 = ((hj3) object3).f();
                            iE2 = kr2.e(iF4, iF4, iB16, iE2);
                        } else {
                            iB15 = jj3.b(i40);
                            iC4 = jj3.a((String) object3);
                            iE2 += iC4 + iB15;
                        }
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 60:
                    if (j(i16, i13, cj3Var)) {
                        Object object4 = unsafe.getObject(cj3Var, j);
                        bl3 bl3VarO5 = o(i13);
                        gy2 gy2Var22 = cl3.a;
                        int iB25 = jj3.b(i16 << 3);
                        int iB26 = ((cj3) object4).b(bl3VarO5);
                        iE2 = kr2.e(iB26, iB26, iB25, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 61:
                    if (j(i16, i13, cj3Var)) {
                        hj3 hj3Var2 = (hj3) unsafe.getObject(cj3Var, j);
                        iB16 = jj3.b(i16 << 3);
                        iF4 = hj3Var2.f();
                        iE2 = kr2.e(iF4, iF4, iB16, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 62:
                    if (j(i16, i13, cj3Var)) {
                        iK = k(j, cj3Var);
                        iB17 = jj3.b(i16 << 3);
                        iE2 = kr2.d(iK, iB17, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 63:
                    if (j(i16, i13, cj3Var)) {
                        long jK2 = k(j, cj3Var);
                        iB15 = jj3.b(i16 << 3);
                        iC4 = jj3.c(jK2);
                        iE2 += iC4 + iB15;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 64:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 4, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 65:
                    if (j(i16, i13, cj3Var)) {
                        iE2 = kr2.d(i16 << 3, 8, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 66:
                    if (j(i16, i13, cj3Var)) {
                        int iK2 = k(j, cj3Var);
                        iB17 = jj3.b(i16 << 3);
                        iK = (iK2 >> 31) ^ (iK2 + iK2);
                        iE2 = kr2.d(iK, iB17, iE2);
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 67:
                    if (j(i16, i13, cj3Var)) {
                        long jN3 = n(j, cj3Var);
                        iB15 = jj3.b(i16 << 3);
                        iC4 = jj3.c((jN3 >> 63) ^ (jN3 + jN3));
                        iE2 += iC4 + iB15;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                case 68:
                    if (j(i16, i13, cj3Var)) {
                        cj3 cj3Var4 = (cj3) unsafe.getObject(cj3Var, j);
                        bl3 bl3VarO6 = o(i13);
                        gy2 gy2Var23 = cl3.a;
                        int iB27 = jj3.b(i16 << 3);
                        iE2 += cj3Var4.b(bl3VarO6) + iB27 + iB27;
                    }
                    i13 += 3;
                    i11 = 1048575;
                    break;
                default:
                    i13 += 3;
                    i11 = 1048575;
                    break;
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:44:0x00db A[PHI: r1
  0x00db: PHI (r1v35 int) = (r1v11 int), (r1v36 int) binds: [B:85:0x01ea, B:43:0x00d9] A[DONT_GENERATE, DONT_INLINE]] */
    @Override // defpackage.bl3
    public final int g(vj3 vj3Var) {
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
                vj3Var.zzc.getClass();
                return (i6 * 53) + 506991;
            }
            int iM = m(i5);
            int i7 = 1048575 & iM;
            int iL = l(iM);
            int i8 = iArr[i5];
            long j = i7;
            int i9 = 1237;
            int iHashCode = 37;
            switch (iL) {
                case 0:
                    i = i6 * 53;
                    jDoubleToLongBits = Double.doubleToLongBits(il3.c.r(j, vj3Var));
                    Charset charset = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 1:
                    i2 = i6 * 53;
                    iFloatToIntBits = Float.floatToIntBits(il3.c.s(j, vj3Var));
                    i6 = iFloatToIntBits + i2;
                    break;
                case 2:
                    i = i6 * 53;
                    jDoubleToLongBits = il3.f(j, vj3Var);
                    Charset charset2 = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 3:
                    i = i6 * 53;
                    jDoubleToLongBits = il3.f(j, vj3Var);
                    Charset charset3 = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 4:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 5:
                    i = i6 * 53;
                    jDoubleToLongBits = il3.f(j, vj3Var);
                    Charset charset4 = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 6:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 7:
                    i3 = i6 * 53;
                    boolean zX = il3.c.x(j, vj3Var);
                    Charset charset5 = zj3.a;
                    if (zX) {
                        i9 = 1231;
                    }
                    i6 = i9 + i3;
                    break;
                case 8:
                    i2 = i6 * 53;
                    iFloatToIntBits = ((String) il3.g(j, vj3Var)).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 9:
                    i4 = i6 * 53;
                    Object objG = il3.g(j, vj3Var);
                    if (objG != null) {
                        iHashCode = objG.hashCode();
                    }
                    i6 = i4 + iHashCode;
                    break;
                case 10:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 11:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 12:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 13:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 14:
                    i = i6 * 53;
                    jDoubleToLongBits = il3.f(j, vj3Var);
                    Charset charset6 = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 15:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.e(j, vj3Var);
                    i6 = iFloatToIntBits + i2;
                    break;
                case 16:
                    i = i6 * 53;
                    jDoubleToLongBits = il3.f(j, vj3Var);
                    Charset charset7 = zj3.a;
                    i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    break;
                case 17:
                    i4 = i6 * 53;
                    Object objG2 = il3.g(j, vj3Var);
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
                    iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 50:
                    i2 = i6 * 53;
                    iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                    i6 = iFloatToIntBits + i2;
                    break;
                case 51:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = Double.doubleToLongBits(((Double) il3.g(j, vj3Var)).doubleValue());
                        Charset charset8 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 52:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = Float.floatToIntBits(((Float) il3.g(j, vj3Var)).floatValue());
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 53:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = n(j, vj3Var);
                        Charset charset9 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 54:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = n(j, vj3Var);
                        Charset charset10 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 55:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 56:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = n(j, vj3Var);
                        Charset charset11 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 57:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 58:
                    if (j(i8, i5, vj3Var)) {
                        i3 = i6 * 53;
                        boolean zBooleanValue = ((Boolean) il3.g(j, vj3Var)).booleanValue();
                        Charset charset12 = zj3.a;
                        if (zBooleanValue) {
                            i9 = 1231;
                        }
                        i6 = i9 + i3;
                    }
                    break;
                case 59:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = ((String) il3.g(j, vj3Var)).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 60:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 61:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 62:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 63:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 64:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 65:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = n(j, vj3Var);
                        Charset charset13 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 66:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = k(j, vj3Var);
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
                case 67:
                    if (j(i8, i5, vj3Var)) {
                        i = i6 * 53;
                        jDoubleToLongBits = n(j, vj3Var);
                        Charset charset14 = zj3.a;
                        i6 = i + ((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32)));
                    }
                    break;
                case 68:
                    if (j(i8, i5, vj3Var)) {
                        i2 = i6 * 53;
                        iFloatToIntBits = il3.g(j, vj3Var).hashCode();
                        i6 = iFloatToIntBits + i2;
                    }
                    break;
            }
            i5 += 3;
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:117:0x0339  */
    /* JADX WARN: Code duplicated, block: B:122:0x0345  */
    /* JADX WARN: Code duplicated, block: B:123:0x0356  */
    /* JADX WARN: Code duplicated, block: B:124:0x0367  */
    /* JADX WARN: Code duplicated, block: B:126:0x0370  */
    /* JADX WARN: Code duplicated, block: B:128:0x0378  */
    /* JADX WARN: Code duplicated, block: B:129:0x0385  */
    /* JADX WARN: Code duplicated, block: B:130:0x0391  */
    /* JADX WARN: Code duplicated, block: B:132:0x0395  */
    /* JADX WARN: Code duplicated, block: B:134:0x03a2  */
    /* JADX WARN: Code duplicated, block: B:135:0x03aa  */
    /* JADX WARN: Code duplicated, block: B:136:0x03b5  */
    /* JADX WARN: Code duplicated, block: B:137:0x03bc  */
    /* JADX WARN: Code duplicated, block: B:139:0x03c0  */
    /* JADX WARN: Code duplicated, block: B:140:0x03cb  */
    /* JADX WARN: Code duplicated, block: B:141:0x03d2  */
    /* JADX WARN: Code duplicated, block: B:142:0x03da  */
    /* JADX WARN: Code duplicated, block: B:143:0x03e0  */
    /* JADX WARN: Code duplicated, block: B:144:0x03e6  */
    /* JADX WARN: Code duplicated, block: B:145:0x03f2  */
    /* JADX WARN: Code duplicated, block: B:146:0x03fd  */
    /* JADX WARN: Code duplicated, block: B:147:0x0408  */
    /* JADX WARN: Code duplicated, block: B:148:0x040f  */
    /* JADX WARN: Code duplicated, block: B:275:0x0341 A[SYNTHETIC] */
    @Override // defpackage.bl3
    public final void h(Object obj, qw2 qw2Var) throws IOException {
        int i;
        int i2;
        int i3;
        boolean z;
        int iC;
        int iF;
        int iB;
        int iB2;
        int i4;
        int iB3;
        int iC2;
        int iF2;
        int iB4;
        ij3 ij3Var = (ij3) qw2Var.b;
        int i5 = 1048575;
        int i6 = 1048575;
        int i7 = 0;
        int i8 = 0;
        while (true) {
            int[] iArr = this.a;
            if (i7 >= iArr.length) {
                gl3 gl3Var = ((vj3) obj).zzc;
                return;
            }
            int iM = m(i7);
            int iL = l(iM);
            int i9 = iArr[i7];
            Unsafe unsafe = h;
            if (iL <= 17) {
                int i10 = iArr[i7 + 2];
                int i11 = i10 & i5;
                if (i11 != i6) {
                    i8 = i11 == i5 ? 0 : unsafe.getInt(obj, i11);
                    i6 = i11;
                }
                i = 1 << (i10 >>> 20);
            } else {
                i = 0;
            }
            long j = iM & i5;
            int i12 = 1;
            int i13 = 2;
            switch (iL) {
                case 0:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.m(i9, Double.doubleToRawLongBits(il3.c.r(j, obj)));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 1:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.k(i9, Float.floatToRawIntBits(il3.c.s(j, obj)));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 2:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.u(i9, unsafe.getLong(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 3:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.u(i9, unsafe.getLong(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 4:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.o(i9, unsafe.getInt(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 5:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.m(i9, unsafe.getLong(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 6:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.k(i9, unsafe.getInt(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 7:
                    if (v(obj, i7, i6, i8, i)) {
                        byte bX = il3.c.x(j, obj);
                        ij3Var.e(11);
                        ij3Var.h(i9 << 3);
                        byte[] bArr = ij3Var.d;
                        int i14 = ij3Var.f;
                        bArr[i14] = bX;
                        ij3Var.f = i14 + 1;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 8:
                    if (v(obj, i7, i6, i8, i)) {
                        Object object = unsafe.getObject(obj, j);
                        if (object instanceof String) {
                            ij3Var.t((i9 << 3) | 2);
                            ij3Var.q((String) object);
                        } else {
                            ij3Var.t((i9 << 3) | 2);
                            ij3Var.j((hj3) object);
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 9:
                    if (v(obj, i7, i6, i8, i)) {
                        qw2Var.e(i9, unsafe.getObject(obj, j), o(i7));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 10:
                    if (v(obj, i7, i6, i8, i)) {
                        hj3 hj3Var = (hj3) unsafe.getObject(obj, j);
                        ij3Var.t((i9 << 3) | 2);
                        ij3Var.j(hj3Var);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 11:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.s(i9, unsafe.getInt(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 12:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.o(i9, unsafe.getInt(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 13:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.k(i9, unsafe.getInt(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 14:
                    if (v(obj, i7, i6, i8, i)) {
                        ij3Var.m(i9, unsafe.getLong(obj, j));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 15:
                    if (v(obj, i7, i6, i8, i)) {
                        int i15 = unsafe.getInt(obj, j);
                        ij3Var.s(i9, (i15 >> 31) ^ (i15 + i15));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 16:
                    if (v(obj, i7, i6, i8, i)) {
                        long j2 = unsafe.getLong(obj, j);
                        ij3Var.u(i9, (j2 >> 63) ^ (j2 + j2));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 17:
                    if (v(obj, i7, i6, i8, i)) {
                        Object object2 = unsafe.getObject(obj, j);
                        ij3Var.r(i9, 3);
                        o(i7).h((cj3) object2, qw2Var);
                        ij3Var.r(i9, 4);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 18:
                    i6 = i6;
                    i8 = i8;
                    cl3.q(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 19:
                    i6 = i6;
                    i8 = i8;
                    cl3.u(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 20:
                    i6 = i6;
                    i8 = i8;
                    cl3.w(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 21:
                    i6 = i6;
                    i8 = i8;
                    cl3.d(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 22:
                    i6 = i6;
                    i8 = i8;
                    cl3.v(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 23:
                    i6 = i6;
                    i8 = i8;
                    cl3.t(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 24:
                    i6 = i6;
                    i8 = i8;
                    cl3.s(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 25:
                    i6 = i6;
                    i8 = i8;
                    cl3.p(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 26:
                    i2 = i6;
                    i3 = i8;
                    int i16 = iArr[i7];
                    List list = (List) unsafe.getObject(obj, j);
                    gy2 gy2Var = cl3.a;
                    if (list != null && !list.isEmpty()) {
                        for (int i17 = 0; i17 < list.size(); i17++) {
                            String str = (String) list.get(i17);
                            ij3Var.t((i16 << 3) | 2);
                            ij3Var.q(str);
                        }
                    }
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 27:
                    i2 = i6;
                    i3 = i8;
                    int i18 = iArr[i7];
                    List list2 = (List) unsafe.getObject(obj, j);
                    bl3 bl3VarO = o(i7);
                    gy2 gy2Var2 = cl3.a;
                    if (list2 != null && !list2.isEmpty()) {
                        for (int i19 = 0; i19 < list2.size(); i19++) {
                            qw2Var.e(i18, list2.get(i19), bl3VarO);
                        }
                    }
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 28:
                    i2 = i6;
                    i3 = i8;
                    int i20 = iArr[i7];
                    List list3 = (List) unsafe.getObject(obj, j);
                    gy2 gy2Var3 = cl3.a;
                    if (list3 != null && !list3.isEmpty()) {
                        for (int i21 = 0; i21 < list3.size(); i21++) {
                            hj3 hj3Var2 = (hj3) list3.get(i21);
                            ij3Var.t((i20 << 3) | 2);
                            ij3Var.j(hj3Var2);
                        }
                    }
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 29:
                    z = false;
                    cl3.c(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 30:
                    z = false;
                    cl3.r(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 31:
                    z = false;
                    cl3.x(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 32:
                    z = false;
                    cl3.y(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 33:
                    z = false;
                    cl3.a(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 34:
                    z = false;
                    cl3.b(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, false);
                    i6 = i6;
                    i8 = i8;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 35:
                    i2 = i6;
                    i3 = i8;
                    cl3.q(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 36:
                    i2 = i6;
                    i3 = i8;
                    cl3.u(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 37:
                    i2 = i6;
                    i3 = i8;
                    cl3.w(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 38:
                    i2 = i6;
                    i3 = i8;
                    cl3.d(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 39:
                    i2 = i6;
                    i3 = i8;
                    cl3.v(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 40:
                    i2 = i6;
                    i3 = i8;
                    cl3.t(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 41:
                    i2 = i6;
                    i3 = i8;
                    cl3.s(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 42:
                    i2 = i6;
                    i3 = i8;
                    cl3.p(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 43:
                    i2 = i6;
                    i3 = i8;
                    cl3.c(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 44:
                    i2 = i6;
                    i3 = i8;
                    cl3.r(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 45:
                    i2 = i6;
                    i3 = i8;
                    cl3.x(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 46:
                    i2 = i6;
                    i3 = i8;
                    cl3.y(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 47:
                    i2 = i6;
                    i3 = i8;
                    cl3.a(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 48:
                    i2 = i6;
                    i3 = i8;
                    cl3.b(iArr[i7], (List) unsafe.getObject(obj, j), qw2Var, true);
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 49:
                    i2 = i6;
                    i3 = i8;
                    int i22 = iArr[i7];
                    List list4 = (List) unsafe.getObject(obj, j);
                    bl3 bl3VarO2 = o(i7);
                    gy2 gy2Var4 = cl3.a;
                    if (list4 != null && !list4.isEmpty()) {
                        for (int i23 = 0; i23 < list4.size(); i23++) {
                            cj3 cj3Var = (cj3) list4.get(i23);
                            ij3Var.r(i22, 3);
                            bl3VarO2.h(cj3Var, qw2Var);
                            ij3Var.r(i22, 4);
                        }
                    }
                    i6 = i2;
                    i8 = i3;
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 50:
                    Object object3 = unsafe.getObject(obj, j);
                    if (object3 != null) {
                        int i24 = i7 / 3;
                        jk3 jk3Var = ((kk3) this.b[i24 + i24]).a;
                        for (Map.Entry entry : ((lk3) object3).entrySet()) {
                            ij3Var.r(i9, i13);
                            Object key = entry.getKey();
                            Object value = entry.getValue();
                            ll3 ll3Var = jk3Var.zza;
                            ll3 ll3Var2 = jk3Var.zzb;
                            int i25 = sj3.c;
                            int iB5 = jj3.b(8);
                            ll3 ll3Var3 = ll3.zzj;
                            if (ll3Var == ll3Var3) {
                                iB5 += iB5;
                            }
                            vl3 vl3Var = vl3.zza;
                            switch (ll3Var.ordinal()) {
                                case 0:
                                    ((Double) key).getClass();
                                    iC = 8;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key2 = entry.getKey();
                                            Object value2 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key2);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value2);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key3 = entry.getKey();
                                            Object value3 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key3);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value3);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key4 = entry.getKey();
                                            Object value4 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key4);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value4);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key5 = entry.getKey();
                                            Object value5 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key5);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value5);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key6 = entry.getKey();
                                            Object value6 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key6);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value6);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key7 = entry.getKey();
                                            Object value7 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key7);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value7);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key8 = entry.getKey();
                                            Object value8 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key8);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value8);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key9 = entry.getKey();
                                            Object value9 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key9);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value9);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key10 = entry.getKey();
                                            Object value10 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key10);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value10);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11 = entry.getKey();
                                            Object value11 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key12 = entry.getKey();
                                            Object value12 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key12);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value12);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key13 = entry.getKey();
                                            Object value13 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key13);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value13);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key14 = entry.getKey();
                                            Object value14 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key14);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value14);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key15 = entry.getKey();
                                            Object value15 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key15);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value15);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key16 = entry.getKey();
                                            Object value16 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key16);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value16);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key17 = entry.getKey();
                                            Object value17 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key17);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value17);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue >> 31) ^ (iIntValue + iIntValue));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key18 = entry.getKey();
                                            Object value18 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key18);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value18);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue >> 63) ^ (jLongValue + jLongValue));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key19 = entry.getKey();
                                            Object value19 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key19);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value19);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 1:
                                    ((Float) key).getClass();
                                    iC = 4;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key110 = entry.getKey();
                                            Object value110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111 = entry.getKey();
                                            Object value111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key112 = entry.getKey();
                                            Object value112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key113 = entry.getKey();
                                            Object value113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key114 = entry.getKey();
                                            Object value114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key115 = entry.getKey();
                                            Object value115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key116 = entry.getKey();
                                            Object value116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key117 = entry.getKey();
                                            Object value117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key118 = entry.getKey();
                                            Object value118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key119 = entry.getKey();
                                            Object value119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1110 = entry.getKey();
                                            Object value1110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111 = entry.getKey();
                                            Object value1111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1112 = entry.getKey();
                                            Object value1112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1113 = entry.getKey();
                                            Object value1113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1114 = entry.getKey();
                                            Object value1114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1115 = entry.getKey();
                                            Object value1115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue2 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue2 >> 31) ^ (iIntValue2 + iIntValue2));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1116 = entry.getKey();
                                            Object value1116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue2 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue2 >> 63) ^ (jLongValue2 + jLongValue2));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1117 = entry.getKey();
                                            Object value1117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 2:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = jj3.c(((Long) key).longValue());
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1118 = entry.getKey();
                                            Object value1118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1119 = entry.getKey();
                                            Object value1119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11110 = entry.getKey();
                                            Object value11110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111 = entry.getKey();
                                            Object value11111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11112 = entry.getKey();
                                            Object value11112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11113 = entry.getKey();
                                            Object value11113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11114 = entry.getKey();
                                            Object value11114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11115 = entry.getKey();
                                            Object value11115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11116 = entry.getKey();
                                            Object value11116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11117 = entry.getKey();
                                            Object value11117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11118 = entry.getKey();
                                            Object value11118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11119 = entry.getKey();
                                            Object value11119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111110 = entry.getKey();
                                            Object value111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111 = entry.getKey();
                                            Object value111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111112 = entry.getKey();
                                            Object value111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111113 = entry.getKey();
                                            Object value111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue3 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue3 >> 31) ^ (iIntValue3 + iIntValue3));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111114 = entry.getKey();
                                            Object value111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue3 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue3 >> 63) ^ (jLongValue3 + jLongValue3));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111115 = entry.getKey();
                                            Object value111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 3:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = jj3.c(((Long) key).longValue());
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111116 = entry.getKey();
                                            Object value111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111117 = entry.getKey();
                                            Object value111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111118 = entry.getKey();
                                            Object value111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111119 = entry.getKey();
                                            Object value111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111110 = entry.getKey();
                                            Object value1111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111 = entry.getKey();
                                            Object value1111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111112 = entry.getKey();
                                            Object value1111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111113 = entry.getKey();
                                            Object value1111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111114 = entry.getKey();
                                            Object value1111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111115 = entry.getKey();
                                            Object value1111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111116 = entry.getKey();
                                            Object value1111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111117 = entry.getKey();
                                            Object value1111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111118 = entry.getKey();
                                            Object value1111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111119 = entry.getKey();
                                            Object value1111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111110 = entry.getKey();
                                            Object value11111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111 = entry.getKey();
                                            Object value11111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue4 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue4 >> 31) ^ (iIntValue4 + iIntValue4));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111112 = entry.getKey();
                                            Object value11111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue4 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue4 >> 63) ^ (jLongValue4 + jLongValue4));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111113 = entry.getKey();
                                            Object value11111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 4:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = jj3.c(((Integer) key).intValue());
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111114 = entry.getKey();
                                            Object value11111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111115 = entry.getKey();
                                            Object value11111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111116 = entry.getKey();
                                            Object value11111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111117 = entry.getKey();
                                            Object value11111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111118 = entry.getKey();
                                            Object value11111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111119 = entry.getKey();
                                            Object value11111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111110 = entry.getKey();
                                            Object value111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111 = entry.getKey();
                                            Object value111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111112 = entry.getKey();
                                            Object value111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111113 = entry.getKey();
                                            Object value111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111114 = entry.getKey();
                                            Object value111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111115 = entry.getKey();
                                            Object value111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111116 = entry.getKey();
                                            Object value111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111117 = entry.getKey();
                                            Object value111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111118 = entry.getKey();
                                            Object value111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111119 = entry.getKey();
                                            Object value111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue5 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue5 >> 31) ^ (iIntValue5 + iIntValue5));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111110 = entry.getKey();
                                            Object value1111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue5 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue5 >> 63) ^ (jLongValue5 + jLongValue5));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111 = entry.getKey();
                                            Object value1111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 5:
                                    ((Long) key).getClass();
                                    iC = 8;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111112 = entry.getKey();
                                            Object value1111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111113 = entry.getKey();
                                            Object value1111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111114 = entry.getKey();
                                            Object value1111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111115 = entry.getKey();
                                            Object value1111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111116 = entry.getKey();
                                            Object value1111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111117 = entry.getKey();
                                            Object value1111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111118 = entry.getKey();
                                            Object value1111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111119 = entry.getKey();
                                            Object value1111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111110 = entry.getKey();
                                            Object value11111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111 = entry.getKey();
                                            Object value11111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111112 = entry.getKey();
                                            Object value11111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111113 = entry.getKey();
                                            Object value11111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111114 = entry.getKey();
                                            Object value11111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111115 = entry.getKey();
                                            Object value11111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111116 = entry.getKey();
                                            Object value11111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111117 = entry.getKey();
                                            Object value11111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue6 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue6 >> 31) ^ (iIntValue6 + iIntValue6));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111118 = entry.getKey();
                                            Object value11111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue6 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue6 >> 63) ^ (jLongValue6 + jLongValue6));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111119 = entry.getKey();
                                            Object value11111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 6:
                                    ((Integer) key).getClass();
                                    iC = 4;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111110 = entry.getKey();
                                            Object value111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111 = entry.getKey();
                                            Object value111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111112 = entry.getKey();
                                            Object value111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111113 = entry.getKey();
                                            Object value111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111114 = entry.getKey();
                                            Object value111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111115 = entry.getKey();
                                            Object value111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111116 = entry.getKey();
                                            Object value111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111117 = entry.getKey();
                                            Object value111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111118 = entry.getKey();
                                            Object value111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111119 = entry.getKey();
                                            Object value111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111110 = entry.getKey();
                                            Object value1111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111 = entry.getKey();
                                            Object value1111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111112 = entry.getKey();
                                            Object value1111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111113 = entry.getKey();
                                            Object value1111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111114 = entry.getKey();
                                            Object value1111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111115 = entry.getKey();
                                            Object value1111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue7 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue7 >> 31) ^ (iIntValue7 + iIntValue7));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111116 = entry.getKey();
                                            Object value1111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue7 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue7 >> 63) ^ (jLongValue7 + jLongValue7));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111117 = entry.getKey();
                                            Object value1111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 7:
                                    i6 = i6;
                                    i8 = i8;
                                    ((Boolean) key).getClass();
                                    iC = i12;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111118 = entry.getKey();
                                            Object value1111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111119 = entry.getKey();
                                            Object value1111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111110 = entry.getKey();
                                            Object value11111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111 = entry.getKey();
                                            Object value11111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111112 = entry.getKey();
                                            Object value11111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111113 = entry.getKey();
                                            Object value11111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111114 = entry.getKey();
                                            Object value11111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111115 = entry.getKey();
                                            Object value11111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111116 = entry.getKey();
                                            Object value11111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111117 = entry.getKey();
                                            Object value11111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111118 = entry.getKey();
                                            Object value11111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111119 = entry.getKey();
                                            Object value11111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111110 = entry.getKey();
                                            Object value111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111 = entry.getKey();
                                            Object value111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111112 = entry.getKey();
                                            Object value111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111113 = entry.getKey();
                                            Object value111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue8 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue8 >> 31) ^ (iIntValue8 + iIntValue8));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111114 = entry.getKey();
                                            Object value111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue8 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue8 >> 63) ^ (jLongValue8 + jLongValue8));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111115 = entry.getKey();
                                            Object value111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 8:
                                    i6 = i6;
                                    i8 = i8;
                                    if (key instanceof hj3) {
                                        iF = ((hj3) key).f();
                                        iB = jj3.b(iF);
                                        iC = iF + iB;
                                    } else {
                                        iC = jj3.a((String) key);
                                    }
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111116 = entry.getKey();
                                            Object value111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111117 = entry.getKey();
                                            Object value111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111118 = entry.getKey();
                                            Object value111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111119 = entry.getKey();
                                            Object value111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111110 = entry.getKey();
                                            Object value1111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111 = entry.getKey();
                                            Object value1111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111112 = entry.getKey();
                                            Object value1111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111113 = entry.getKey();
                                            Object value1111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111114 = entry.getKey();
                                            Object value1111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111115 = entry.getKey();
                                            Object value1111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111116 = entry.getKey();
                                            Object value1111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111117 = entry.getKey();
                                            Object value1111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111118 = entry.getKey();
                                            Object value1111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111119 = entry.getKey();
                                            Object value1111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111110 = entry.getKey();
                                            Object value11111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111 = entry.getKey();
                                            Object value11111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue9 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue9 >> 31) ^ (iIntValue9 + iIntValue9));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111112 = entry.getKey();
                                            Object value11111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue9 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue9 >> 63) ^ (jLongValue9 + jLongValue9));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111113 = entry.getKey();
                                            Object value11111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 9:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = ((cj3) key).c();
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111114 = entry.getKey();
                                            Object value11111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111115 = entry.getKey();
                                            Object value11111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111116 = entry.getKey();
                                            Object value11111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111117 = entry.getKey();
                                            Object value11111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111118 = entry.getKey();
                                            Object value11111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111119 = entry.getKey();
                                            Object value11111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111110 = entry.getKey();
                                            Object value111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111 = entry.getKey();
                                            Object value111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111112 = entry.getKey();
                                            Object value111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111113 = entry.getKey();
                                            Object value111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111114 = entry.getKey();
                                            Object value111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111115 = entry.getKey();
                                            Object value111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111116 = entry.getKey();
                                            Object value111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111117 = entry.getKey();
                                            Object value111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111118 = entry.getKey();
                                            Object value111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111119 = entry.getKey();
                                            Object value111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue10 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue10 >> 31) ^ (iIntValue10 + iIntValue10));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111110 = entry.getKey();
                                            Object value1111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue10 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue10 >> 63) ^ (jLongValue10 + jLongValue10));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111 = entry.getKey();
                                            Object value1111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 10:
                                    i6 = i6;
                                    i8 = i8;
                                    iF = ((cj3) key).c();
                                    iB = jj3.b(iF);
                                    iC = iF + iB;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111112 = entry.getKey();
                                            Object value1111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111113 = entry.getKey();
                                            Object value1111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111114 = entry.getKey();
                                            Object value1111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111115 = entry.getKey();
                                            Object value1111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111116 = entry.getKey();
                                            Object value1111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111117 = entry.getKey();
                                            Object value1111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111118 = entry.getKey();
                                            Object value1111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111119 = entry.getKey();
                                            Object value1111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111110 = entry.getKey();
                                            Object value11111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111 = entry.getKey();
                                            Object value11111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111112 = entry.getKey();
                                            Object value11111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111113 = entry.getKey();
                                            Object value11111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111114 = entry.getKey();
                                            Object value11111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111115 = entry.getKey();
                                            Object value11111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111116 = entry.getKey();
                                            Object value11111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111117 = entry.getKey();
                                            Object value11111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue11 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue11 >> 31) ^ (iIntValue11 + iIntValue11));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111118 = entry.getKey();
                                            Object value11111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue11 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue11 >> 63) ^ (jLongValue11 + jLongValue11));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111119 = entry.getKey();
                                            Object value11111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 11:
                                    i6 = i6;
                                    i8 = i8;
                                    if (key instanceof hj3) {
                                        iF = ((hj3) key).f();
                                        iB = jj3.b(iF);
                                    } else {
                                        iF = ((byte[]) key).length;
                                        iB = jj3.b(iF);
                                    }
                                    iC = iF + iB;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111110 = entry.getKey();
                                            Object value111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111 = entry.getKey();
                                            Object value111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111112 = entry.getKey();
                                            Object value111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111113 = entry.getKey();
                                            Object value111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111114 = entry.getKey();
                                            Object value111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111115 = entry.getKey();
                                            Object value111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111116 = entry.getKey();
                                            Object value111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111117 = entry.getKey();
                                            Object value111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111118 = entry.getKey();
                                            Object value111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111119 = entry.getKey();
                                            Object value111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111110 = entry.getKey();
                                            Object value1111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111 = entry.getKey();
                                            Object value1111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111112 = entry.getKey();
                                            Object value1111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111113 = entry.getKey();
                                            Object value1111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111114 = entry.getKey();
                                            Object value1111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111115 = entry.getKey();
                                            Object value1111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue12 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue12 >> 31) ^ (iIntValue12 + iIntValue12));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111116 = entry.getKey();
                                            Object value1111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue12 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue12 >> 63) ^ (jLongValue12 + jLongValue12));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111117 = entry.getKey();
                                            Object value1111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 12:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = jj3.b(((Integer) key).intValue());
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111118 = entry.getKey();
                                            Object value1111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111119 = entry.getKey();
                                            Object value1111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111110 = entry.getKey();
                                            Object value11111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111 = entry.getKey();
                                            Object value11111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111112 = entry.getKey();
                                            Object value11111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111113 = entry.getKey();
                                            Object value11111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111114 = entry.getKey();
                                            Object value11111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111115 = entry.getKey();
                                            Object value11111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111116 = entry.getKey();
                                            Object value11111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111117 = entry.getKey();
                                            Object value11111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111118 = entry.getKey();
                                            Object value11111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111119 = entry.getKey();
                                            Object value11111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111110 = entry.getKey();
                                            Object value111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111 = entry.getKey();
                                            Object value111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111112 = entry.getKey();
                                            Object value111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111113 = entry.getKey();
                                            Object value111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue13 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue13 >> 31) ^ (iIntValue13 + iIntValue13));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111114 = entry.getKey();
                                            Object value111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue13 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue13 >> 63) ^ (jLongValue13 + jLongValue13));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111115 = entry.getKey();
                                            Object value111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 13:
                                    i6 = i6;
                                    i8 = i8;
                                    iC = jj3.c(((Integer) key).intValue());
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111116 = entry.getKey();
                                            Object value111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111117 = entry.getKey();
                                            Object value111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111118 = entry.getKey();
                                            Object value111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111119 = entry.getKey();
                                            Object value111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111110 = entry.getKey();
                                            Object value1111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111 = entry.getKey();
                                            Object value1111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111112 = entry.getKey();
                                            Object value1111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111113 = entry.getKey();
                                            Object value1111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111114 = entry.getKey();
                                            Object value1111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111115 = entry.getKey();
                                            Object value1111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111116 = entry.getKey();
                                            Object value1111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111117 = entry.getKey();
                                            Object value1111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111118 = entry.getKey();
                                            Object value1111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111119 = entry.getKey();
                                            Object value1111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111110 = entry.getKey();
                                            Object value11111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111 = entry.getKey();
                                            Object value11111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue14 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue14 >> 31) ^ (iIntValue14 + iIntValue14));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111112 = entry.getKey();
                                            Object value11111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue14 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue14 >> 63) ^ (jLongValue14 + jLongValue14));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111113 = entry.getKey();
                                            Object value11111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 14:
                                    ((Integer) key).getClass();
                                    iC = 4;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111114 = entry.getKey();
                                            Object value11111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111115 = entry.getKey();
                                            Object value11111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111116 = entry.getKey();
                                            Object value11111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111117 = entry.getKey();
                                            Object value11111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111118 = entry.getKey();
                                            Object value11111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111119 = entry.getKey();
                                            Object value11111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111110 = entry.getKey();
                                            Object value111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111 = entry.getKey();
                                            Object value111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111112 = entry.getKey();
                                            Object value111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111113 = entry.getKey();
                                            Object value111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111114 = entry.getKey();
                                            Object value111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111115 = entry.getKey();
                                            Object value111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111116 = entry.getKey();
                                            Object value111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111117 = entry.getKey();
                                            Object value111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111118 = entry.getKey();
                                            Object value111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111119 = entry.getKey();
                                            Object value111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue15 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue15 >> 31) ^ (iIntValue15 + iIntValue15));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111110 = entry.getKey();
                                            Object value1111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue15 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue15 >> 63) ^ (jLongValue15 + jLongValue15));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111 = entry.getKey();
                                            Object value1111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 15:
                                    ((Long) key).getClass();
                                    iC = 8;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111112 = entry.getKey();
                                            Object value1111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111113 = entry.getKey();
                                            Object value1111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111114 = entry.getKey();
                                            Object value1111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111115 = entry.getKey();
                                            Object value1111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111116 = entry.getKey();
                                            Object value1111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111117 = entry.getKey();
                                            Object value1111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111118 = entry.getKey();
                                            Object value1111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111119 = entry.getKey();
                                            Object value1111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111110 = entry.getKey();
                                            Object value11111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111 = entry.getKey();
                                            Object value11111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111112 = entry.getKey();
                                            Object value11111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111113 = entry.getKey();
                                            Object value11111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111114 = entry.getKey();
                                            Object value11111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111115 = entry.getKey();
                                            Object value11111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111116 = entry.getKey();
                                            Object value11111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111117 = entry.getKey();
                                            Object value11111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue16 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue16 >> 31) ^ (iIntValue16 + iIntValue16));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111118 = entry.getKey();
                                            Object value11111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue16 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue16 >> 63) ^ (jLongValue16 + jLongValue16));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111119 = entry.getKey();
                                            Object value11111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 16:
                                    int iIntValue17 = ((Integer) key).intValue();
                                    iB2 = jj3.b((iIntValue17 >> 31) ^ (iIntValue17 + iIntValue17));
                                    i6 = i6;
                                    i8 = i8;
                                    iC = iB2;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111110 = entry.getKey();
                                            Object value111111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111 = entry.getKey();
                                            Object value111111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111112 = entry.getKey();
                                            Object value111111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111113 = entry.getKey();
                                            Object value111111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111114 = entry.getKey();
                                            Object value111111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111115 = entry.getKey();
                                            Object value111111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111116 = entry.getKey();
                                            Object value111111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111117 = entry.getKey();
                                            Object value111111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111118 = entry.getKey();
                                            Object value111111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111119 = entry.getKey();
                                            Object value111111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111110 = entry.getKey();
                                            Object value1111111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111111 = entry.getKey();
                                            Object value1111111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111112 = entry.getKey();
                                            Object value1111111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111113 = entry.getKey();
                                            Object value1111111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111114 = entry.getKey();
                                            Object value1111111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111115 = entry.getKey();
                                            Object value1111111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue18 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue18 >> 31) ^ (iIntValue18 + iIntValue18));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111116 = entry.getKey();
                                            Object value1111111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue17 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue17 >> 63) ^ (jLongValue17 + jLongValue17));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111117 = entry.getKey();
                                            Object value1111111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                case 17:
                                    long jLongValue18 = ((Long) key).longValue();
                                    iB2 = jj3.c((jLongValue18 + jLongValue18) ^ (jLongValue18 >> 63));
                                    i6 = i6;
                                    i8 = i8;
                                    iC = iB2;
                                    i4 = iC + iB5;
                                    iB3 = jj3.b(16);
                                    if (ll3Var2 == ll3Var3) {
                                        iB3 += iB3;
                                    }
                                    switch (ll3Var2.ordinal()) {
                                        case 0:
                                            ((Double) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111118 = entry.getKey();
                                            Object value1111111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 1:
                                            ((Float) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key1111111111111111111111111111119 = entry.getKey();
                                            Object value1111111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key1111111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value1111111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 2:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111110 = entry.getKey();
                                            Object value11111111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 3:
                                            iC2 = jj3.c(((Long) value).longValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111111 = entry.getKey();
                                            Object value11111111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 4:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111112 = entry.getKey();
                                            Object value11111111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 5:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111113 = entry.getKey();
                                            Object value11111111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 6:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111114 = entry.getKey();
                                            Object value11111111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 7:
                                            ((Boolean) value).getClass();
                                            iC2 = i12;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111115 = entry.getKey();
                                            Object value11111111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 8:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                                iC2 = iF2 + iB4;
                                            } else {
                                                iC2 = jj3.a((String) value);
                                            }
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111116 = entry.getKey();
                                            Object value11111111111111111111111111111116 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111116);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111116);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 9:
                                            iC2 = ((cj3) value).c();
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111117 = entry.getKey();
                                            Object value11111111111111111111111111111117 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111117);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111117);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 10:
                                            iF2 = ((cj3) value).c();
                                            iB4 = jj3.b(iF2);
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111118 = entry.getKey();
                                            Object value11111111111111111111111111111118 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111118);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111118);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 11:
                                            if (value instanceof hj3) {
                                                iF2 = ((hj3) value).f();
                                                iB4 = jj3.b(iF2);
                                            } else {
                                                iF2 = ((byte[]) value).length;
                                                iB4 = jj3.b(iF2);
                                            }
                                            iC2 = iF2 + iB4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key11111111111111111111111111111119 = entry.getKey();
                                            Object value11111111111111111111111111111119 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key11111111111111111111111111111119);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value11111111111111111111111111111119);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 12:
                                            iC2 = jj3.b(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111110 = entry.getKey();
                                            Object value111111111111111111111111111111110 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111110);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111110);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 13:
                                            iC2 = jj3.c(((Integer) value).intValue());
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111111 = entry.getKey();
                                            Object value111111111111111111111111111111111 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111111);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111111);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 14:
                                            ((Integer) value).getClass();
                                            iC2 = 4;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111112 = entry.getKey();
                                            Object value111111111111111111111111111111112 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111112);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111112);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 15:
                                            ((Long) value).getClass();
                                            iC2 = 8;
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111113 = entry.getKey();
                                            Object value111111111111111111111111111111113 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111113);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111113);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 16:
                                            int iIntValue19 = ((Integer) value).intValue();
                                            iC2 = jj3.b((iIntValue19 >> 31) ^ (iIntValue19 + iIntValue19));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111114 = entry.getKey();
                                            Object value111111111111111111111111111111114 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111114);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111114);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        case 17:
                                            long jLongValue19 = ((Long) value).longValue();
                                            iC2 = jj3.c((jLongValue19 >> 63) ^ (jLongValue19 + jLongValue19));
                                            ij3Var.t(iC2 + iB3 + i4);
                                            Object key111111111111111111111111111111115 = entry.getKey();
                                            Object value111111111111111111111111111111115 = entry.getValue();
                                            sj3.b(ij3Var, jk3Var.zza, i12, key111111111111111111111111111111115);
                                            sj3.b(ij3Var, jk3Var.zzb, 2, value111111111111111111111111111111115);
                                            i13 = 2;
                                            i6 = i6;
                                            i8 = i8;
                                            i12 = 1;
                                            break;
                                        default:
                                            t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                            break;
                                    }
                                    break;
                                default:
                                    t31.b("There is no way to get here, but the compiler thinks otherwise.");
                                    break;
                            }
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 51:
                    if (j(i9, i7, obj)) {
                        ij3Var.m(i9, Double.doubleToRawLongBits(((Double) il3.g(j, obj)).doubleValue()));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 52:
                    if (j(i9, i7, obj)) {
                        ij3Var.k(i9, Float.floatToRawIntBits(((Float) il3.g(j, obj)).floatValue()));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 53:
                    if (j(i9, i7, obj)) {
                        ij3Var.u(i9, n(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 54:
                    if (j(i9, i7, obj)) {
                        ij3Var.u(i9, n(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 55:
                    if (j(i9, i7, obj)) {
                        ij3Var.o(i9, k(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 56:
                    if (j(i9, i7, obj)) {
                        ij3Var.m(i9, n(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 57:
                    if (j(i9, i7, obj)) {
                        ij3Var.k(i9, k(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 58:
                    if (j(i9, i7, obj)) {
                        byte bBooleanValue = ((Boolean) il3.g(j, obj)).booleanValue();
                        ij3Var.e(11);
                        ij3Var.h(i9 << 3);
                        byte[] bArr2 = ij3Var.d;
                        int i26 = ij3Var.f;
                        bArr2[i26] = bBooleanValue;
                        ij3Var.f = i26 + 1;
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 59:
                    if (j(i9, i7, obj)) {
                        Object object4 = unsafe.getObject(obj, j);
                        if (object4 instanceof String) {
                            ij3Var.t((i9 << 3) | 2);
                            ij3Var.q((String) object4);
                        } else {
                            ij3Var.t((i9 << 3) | 2);
                            ij3Var.j((hj3) object4);
                        }
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 60:
                    if (j(i9, i7, obj)) {
                        qw2Var.e(i9, unsafe.getObject(obj, j), o(i7));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 61:
                    if (j(i9, i7, obj)) {
                        hj3 hj3Var3 = (hj3) unsafe.getObject(obj, j);
                        ij3Var.t((i9 << 3) | 2);
                        ij3Var.j(hj3Var3);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 62:
                    if (j(i9, i7, obj)) {
                        ij3Var.s(i9, k(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 63:
                    if (j(i9, i7, obj)) {
                        ij3Var.o(i9, k(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 64:
                    if (j(i9, i7, obj)) {
                        ij3Var.k(i9, k(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 65:
                    if (j(i9, i7, obj)) {
                        ij3Var.m(i9, n(j, obj));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 66:
                    if (j(i9, i7, obj)) {
                        int iK = k(j, obj);
                        ij3Var.s(i9, (iK >> 31) ^ (iK + iK));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 67:
                    if (j(i9, i7, obj)) {
                        long jN = n(j, obj);
                        ij3Var.u(i9, (jN >> 63) ^ (jN + jN));
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                case 68:
                    if (j(i9, i7, obj)) {
                        Object object5 = unsafe.getObject(obj, j);
                        ij3Var.r(i9, 3);
                        o(i7).h((cj3) object5, qw2Var);
                        ij3Var.r(i9, 4);
                    }
                    i7 += 3;
                    i5 = 1048575;
                    break;
                default:
                    i7 += 3;
                    i5 = 1048575;
                    break;
            }
            return;
        }
    }

    public final boolean j(int i, int i2, Object obj) {
        return il3.e((long) (this.a[i2 + 2] & 1048575), obj) == i;
    }

    public final int m(int i) {
        return this.a[i + 1];
    }

    public final bl3 o(int i) {
        int i2 = i / 3;
        int i3 = i2 + i2;
        Object[] objArr = this.b;
        bl3 bl3Var = (bl3) objArr[i3];
        if (bl3Var != null) {
            return bl3Var;
        }
        bl3 bl3VarA = sk3.c.a((Class) objArr[i3 + 1]);
        objArr[i3] = bl3VarA;
        return bl3VarA;
    }

    public final void q(int i, Object obj, Object obj2) {
        if (u(i, obj2)) {
            long jM = m(i) & 1048575;
            Unsafe unsafe = h;
            Object object = unsafe.getObject(obj2, jM);
            if (object == null) {
                ui2.d(this.a[i], obj2);
                return;
            }
            bl3 bl3VarO = o(i);
            if (!u(i, obj)) {
                if (i(object)) {
                    vj3 vj3VarB = bl3VarO.b();
                    bl3VarO.c(vj3VarB, object);
                    unsafe.putObject(obj, jM, vj3VarB);
                } else {
                    unsafe.putObject(obj, jM, object);
                }
                s(i, obj);
                return;
            }
            Object object2 = unsafe.getObject(obj, jM);
            if (!i(object2)) {
                vj3 vj3VarB2 = bl3VarO.b();
                bl3VarO.c(vj3VarB2, object2);
                unsafe.putObject(obj, jM, vj3VarB2);
                object2 = vj3VarB2;
            }
            bl3VarO.c(object2, object);
        }
    }

    public final void r(int i, Object obj, Object obj2) {
        int[] iArr = this.a;
        int i2 = iArr[i];
        if (j(i2, i, obj2)) {
            long jM = m(i) & 1048575;
            Unsafe unsafe = h;
            Object object = unsafe.getObject(obj2, jM);
            if (object == null) {
                ui2.d(iArr[i], obj2);
                return;
            }
            bl3 bl3VarO = o(i);
            if (!j(i2, i, obj)) {
                if (i(object)) {
                    vj3 vj3VarB = bl3VarO.b();
                    bl3VarO.c(vj3VarB, object);
                    unsafe.putObject(obj, jM, vj3VarB);
                } else {
                    unsafe.putObject(obj, jM, object);
                }
                il3.h(obj, iArr[i + 2] & 1048575, i2);
                return;
            }
            Object object2 = unsafe.getObject(obj, jM);
            if (!i(object2)) {
                vj3 vj3VarB2 = bl3VarO.b();
                bl3VarO.c(vj3VarB2, object2);
                unsafe.putObject(obj, jM, vj3VarB2);
                object2 = vj3VarB2;
            }
            bl3VarO.c(object2, object);
        }
    }

    public final void s(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j = 1048575 & i2;
        if (j == 1048575) {
            return;
        }
        il3.h(obj, j, (1 << (i2 >>> 20)) | il3.e(j, obj));
    }

    public final boolean t(vj3 vj3Var, vj3 vj3Var2, int i) {
        return u(i, vj3Var) == u(i, vj3Var2);
    }

    /* JADX WARN: Code duplicated, block: B:72:0x00f5 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:73:0x00f6 A[RETURN] */
    public final boolean u(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j = i2 & 1048575;
        if (j != 1048575) {
            if (((1 << (i2 >>> 20)) & il3.e(j, obj)) != 0) {
                return true;
            }
            return false;
        }
        int iM = m(i);
        long j2 = iM & 1048575;
        switch (l(iM)) {
            case 0:
                if (Double.doubleToRawLongBits(il3.c.r(j2, obj)) != 0) {
                    return true;
                }
                return false;
            case 1:
                if (Float.floatToRawIntBits(il3.c.s(j2, obj)) != 0) {
                    return true;
                }
                return false;
            case 2:
                if (il3.f(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 3:
                if (il3.f(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 4:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 5:
                if (il3.f(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 6:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 7:
                return il3.c.x(j2, obj);
            case 8:
                Object objG = il3.g(j2, obj);
                if (objG instanceof String) {
                    if (((String) objG).isEmpty()) {
                        return false;
                    }
                    return true;
                }
                if (!(objG instanceof hj3)) {
                    p5.g();
                    return false;
                }
                if (hj3.zzb.equals(objG)) {
                    return false;
                }
                return true;
            case 9:
                if (il3.g(j2, obj) != null) {
                    return true;
                }
                return false;
            case 10:
                if (hj3.zzb.equals(il3.g(j2, obj))) {
                    return false;
                }
                return true;
            case 11:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 12:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 13:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 14:
                if (il3.f(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 15:
                if (il3.e(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 16:
                if (il3.f(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 17:
                if (il3.g(j2, obj) != null) {
                    return true;
                }
                return false;
            default:
                p5.g();
                return false;
        }
    }

    public final boolean v(Object obj, int i, int i2, int i3, int i4) {
        if (i2 == 1048575) {
            return u(i, obj);
        }
        return (i3 & i4) != 0;
    }
}
