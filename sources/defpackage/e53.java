package defpackage;

import android.os.ParcelFileDescriptor;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Properties;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e53 {
    public static final zm2 e = new zm2("ExtractorTaskFinder");
    public final u43 a;
    public final iu2 b;
    public final by2 c;
    public final ml2 d;

    public e53(u43 u43Var, iu2 iu2Var, by2 by2Var, ml2 ml2Var) {
        this.a = u43Var;
        this.b = iu2Var;
        this.c = by2Var;
        this.d = ml2Var;
    }

    public final jl0 a() {
        u43 u43Var;
        int i;
        int i2;
        zm2 zm2Var;
        t63 t63Var;
        o03 o03Var;
        int i3;
        int i4;
        int i5;
        jl0 i93Var;
        by2 by2Var;
        int i6;
        o03 o03Var2;
        jl0 d83Var;
        int iA;
        l83 l83Var;
        u43 u43Var2 = this.a;
        try {
            u43Var2.e.lock();
            ArrayList arrayList = new ArrayList();
            for (n43 n43Var : u43Var2.d.values()) {
                if (gw.x(n43Var.c.d)) {
                    arrayList.add(n43Var);
                }
            }
            o03 o03Var3 = null;
            if (arrayList.isEmpty()) {
                u43Var2.a();
                return null;
            }
            boolean zA = this.d.a();
            int i7 = 2;
            iu2 iu2Var = this.b;
            int i8 = 1;
            zm2 zm2Var2 = e;
            if (zA) {
                HashMap mapM = iu2Var.m();
                int size = arrayList.size();
                int i9 = 0;
                while (true) {
                    if (i9 >= size) {
                        i = 0;
                        l83Var = null;
                        break;
                    }
                    Object obj = arrayList.get(i9);
                    i9++;
                    n43 n43Var2 = (n43) obj;
                    l43 l43Var = n43Var2.c;
                    Long l = (Long) mapM.get(l43Var.a);
                    if (l != null) {
                        int i10 = size;
                        i = 0;
                        if (l43Var.b == l.longValue()) {
                            zm2Var2.a("Found promote pack task for session %s with pack %s.", Integer.valueOf(n43Var2.a), l43Var.a);
                            int i11 = n43Var2.a;
                            String str = l43Var.a;
                            l83Var = new l83(i11, str, (int) iu2.b(new File(iu2Var.d(), str), true), n43Var2.b, l43Var.b);
                            break;
                        }
                        size = i10;
                    }
                }
                if (l83Var != null) {
                    u43Var2.a();
                    return l83Var;
                }
            } else {
                i = 0;
            }
            int size2 = arrayList.size();
            int i12 = i;
            while (true) {
                if (i12 >= size2) {
                    i2 = i8;
                    zm2Var = zm2Var2;
                    t63Var = null;
                    break;
                }
                Object obj2 = arrayList.get(i12);
                i12++;
                n43 n43Var3 = (n43) obj2;
                try {
                    l43 l43Var2 = n43Var3.c;
                    i2 = i8;
                    zm2 zm2Var3 = zm2Var2;
                    if (iu2Var.h(n43Var3.b, l43Var2.a, l43Var2.b) == l43Var2.f.size()) {
                        Integer numValueOf = Integer.valueOf(n43Var3.a);
                        String str2 = l43Var2.a;
                        Object[] objArr = new Object[2];
                        objArr[i] = numValueOf;
                        objArr[i2] = str2;
                        zm2Var = zm2Var3;
                        zm2Var.a("Found final move task for session %s with pack %s.", objArr);
                        t63Var = new t63(n43Var3.a, l43Var2.a, n43Var3.b, l43Var2.b, l43Var2.c);
                        break;
                    }
                    i8 = i2;
                    zm2Var2 = zm2Var3;
                } catch (IOException e2) {
                    throw new t13("Failed to check number of completed merges for session " + n43Var3.a + ", pack " + n43Var3.c.a, e2, n43Var3.a);
                }
            }
            if (t63Var != null) {
                u43Var2.a();
                return t63Var;
            }
            int size3 = arrayList.size();
            int i13 = i;
            loop3: while (true) {
                if (i13 >= size3) {
                    o03Var = o03Var3;
                    i3 = i7;
                    i4 = i2;
                    i5 = i;
                    i93Var = o03Var;
                    break;
                }
                Object obj3 = arrayList.get(i13);
                i13++;
                n43 n43Var4 = (n43) obj3;
                l43 l43Var3 = n43Var4.c;
                if (gw.x(l43Var3.d)) {
                    ArrayList arrayList2 = l43Var3.f;
                    int size4 = arrayList2.size();
                    o03Var = o03Var3;
                    int i14 = i;
                    while (i14 < size4) {
                        Object obj4 = arrayList2.get(i14);
                        int i15 = i14 + 1;
                        i4 = i2;
                        o43 o43Var = (o43) obj4;
                        i5 = i;
                        i3 = i7;
                        int i16 = size3;
                        if (this.b.k(l43Var3.a, n43Var4.b, l43Var3.b, o43Var.a).exists()) {
                            Integer numValueOf2 = Integer.valueOf(n43Var4.a);
                            String str3 = l43Var3.a;
                            String str4 = o43Var.a;
                            Object[] objArr2 = new Object[3];
                            objArr2[i5] = numValueOf2;
                            objArr2[i4] = str3;
                            objArr2[i3] = str4;
                            zm2Var.a("Found merge task for session %s with pack %s and slice %s.", objArr2);
                            i93Var = new f63(n43Var4.a, l43Var3.a, n43Var4.b, l43Var3.b, o43Var.a);
                            break loop3;
                        }
                        i2 = i4;
                        i = i5;
                        i7 = i3;
                        i14 = i15;
                        size3 = i16;
                    }
                    o03Var3 = o03Var;
                }
            }
            if (i93Var == null) {
                int size5 = arrayList.size();
                int i17 = i5;
                loop5: while (true) {
                    if (i17 >= size5) {
                        i93Var = o03Var;
                        break;
                    }
                    Object obj5 = arrayList.get(i17);
                    i17++;
                    n43 n43Var5 = (n43) obj5;
                    l43 l43Var4 = n43Var5.c;
                    if (gw.x(l43Var4.d)) {
                        ArrayList arrayList3 = l43Var4.f;
                        int size6 = arrayList3.size();
                        int i18 = i5;
                        while (i18 < size6) {
                            Object obj6 = arrayList3.get(i18);
                            i18++;
                            o43 o43Var2 = (o43) obj6;
                            if (b(n43Var5, o43Var2)) {
                                ArrayList arrayList4 = arrayList3;
                                int i19 = size6;
                                int i20 = size5;
                                if (this.b.j(l43Var4.a, n43Var5.b, l43Var4.b, o43Var2.a).exists()) {
                                    Integer numValueOf3 = Integer.valueOf(n43Var5.a);
                                    String str5 = l43Var4.a;
                                    String str6 = o43Var2.a;
                                    Object[] objArr3 = new Object[3];
                                    objArr3[i5] = numValueOf3;
                                    objArr3[i4] = str5;
                                    objArr3[i3] = str6;
                                    zm2Var.a("Found verify task for session %s with pack %s and slice %s.", objArr3);
                                    i93Var = new i93(n43Var5.a, l43Var4.a, n43Var5.b, l43Var4.b, o43Var2.a, o43Var2.b);
                                    break loop5;
                                }
                                arrayList3 = arrayList4;
                                size6 = i19;
                                size5 = i20;
                            }
                        }
                    }
                }
                if (i93Var == null) {
                    int size7 = arrayList.size();
                    int i21 = i5;
                    loop7: while (true) {
                        by2Var = this.c;
                        if (i21 >= size7) {
                            u43Var = u43Var2;
                            i6 = 4;
                            o03Var2 = o03Var;
                            break;
                        }
                        Object obj7 = arrayList.get(i21);
                        i21++;
                        n43 n43Var6 = (n43) obj7;
                        l43 l43Var5 = n43Var6.c;
                        if (gw.x(l43Var5.d)) {
                            ArrayList arrayList5 = l43Var5.f;
                            int size8 = arrayList5.size();
                            int i22 = i5;
                            while (i22 < size8) {
                                i22++;
                                o43 o43Var3 = (o43) arrayList5.get(i22);
                                int i23 = o43Var3.f;
                                int i24 = (i23 == i4 || i23 == i3) ? 1 : i5;
                                String str7 = o43Var3.a;
                                i6 = 4;
                                ArrayList arrayList6 = o43Var3.d;
                                if (i24 == 0) {
                                    iu2 iu2Var2 = this.b;
                                    l43 l43Var6 = n43Var6.c;
                                    u43Var = u43Var2;
                                    try {
                                        ArrayList arrayList7 = arrayList5;
                                        int i25 = size8;
                                        try {
                                            iA = new z83(iu2Var2, l43Var6.a, n43Var6.b, l43Var6.b, o43Var3.a).a();
                                        } catch (IOException e3) {
                                            Object[] objArr4 = new Object[1];
                                            objArr4[i5] = e3;
                                            zm2Var.b("Slice checkpoint corrupt, restarting extraction. %s", objArr4);
                                            iA = i5;
                                        }
                                        if (iA != -1 && ((y33) arrayList6.get(iA)).a) {
                                            Integer numValueOf4 = Integer.valueOf(o43Var3.e);
                                            Integer numValueOf5 = Integer.valueOf(n43Var6.a);
                                            String str8 = n43Var6.c.a;
                                            Integer numValueOf6 = Integer.valueOf(iA);
                                            Object[] objArr5 = new Object[5];
                                            objArr5[i5] = numValueOf4;
                                            objArr5[1] = numValueOf5;
                                            objArr5[2] = str8;
                                            objArr5[3] = str7;
                                            objArr5[4] = numValueOf6;
                                            zm2Var.a("Found extraction task using compression format %s for session %s, pack %s, slice %s, chunk %s.", objArr5);
                                            ParcelFileDescriptor.AutoCloseInputStream autoCloseInputStreamA = by2Var.a(n43Var6.a, n43Var6.c.a, str7, iA);
                                            int i26 = n43Var6.a;
                                            l43 l43Var7 = n43Var6.c;
                                            String str9 = l43Var7.a;
                                            int i27 = n43Var6.b;
                                            long j = l43Var7.b;
                                            String str10 = l43Var7.c;
                                            String str11 = o43Var3.a;
                                            int i28 = o43Var3.e;
                                            int size9 = arrayList6.size();
                                            l43 l43Var8 = n43Var6.c;
                                            o03Var2 = new o03(i26, str9, i27, j, str10, str11, i28, iA, size9, l43Var8.e, l43Var8.d, autoCloseInputStreamA);
                                            break loop7;
                                        }
                                        u43Var2 = u43Var;
                                        arrayList5 = arrayList7;
                                        size8 = i25;
                                    } catch (Throwable th) {
                                        th = th;
                                    }
                                }
                                i4 = 1;
                                i3 = 2;
                            }
                        }
                        i4 = 1;
                        i3 = 2;
                    }
                    if (o03Var2 != null) {
                        u43Var.a();
                        return o03Var2;
                    }
                    int size10 = arrayList.size();
                    int i29 = i5;
                    loop9: while (true) {
                        if (i29 >= size10) {
                            d83Var = o03Var;
                            break;
                        }
                        int i30 = i29 + 1;
                        n43 n43Var7 = (n43) arrayList.get(i29);
                        l43 l43Var9 = n43Var7.c;
                        if (gw.x(l43Var9.d)) {
                            ArrayList arrayList8 = l43Var9.f;
                            int size11 = arrayList8.size();
                            int i31 = i5;
                            while (i31 < size11) {
                                int i32 = i31 + 1;
                                o43 o43Var4 = (o43) arrayList8.get(i31);
                                int i33 = o43Var4.f;
                                int i34 = (i33 == 1 || i33 == 2) ? 1 : i5;
                                String str12 = o43Var4.a;
                                if (i34 != 0) {
                                    if (((y33) o43Var4.d.get(i5)).a && !b(n43Var7, o43Var4)) {
                                        Integer numValueOf7 = Integer.valueOf(o43Var4.f);
                                        Integer numValueOf8 = Integer.valueOf(n43Var7.a);
                                        String str13 = n43Var7.c.a;
                                        Object[] objArr6 = new Object[i6];
                                        objArr6[0] = numValueOf7;
                                        objArr6[1] = numValueOf8;
                                        objArr6[2] = str13;
                                        objArr6[3] = str12;
                                        zm2Var.a("Found patch slice task using patch format %s for session %s, pack %s, slice %s.", objArr6);
                                        ParcelFileDescriptor.AutoCloseInputStream autoCloseInputStreamA2 = by2Var.a(n43Var7.a, n43Var7.c.a, str12, 0);
                                        int i35 = n43Var7.a;
                                        String str14 = n43Var7.c.a;
                                        iu2Var.getClass();
                                        int iB = (int) iu2.b(new File(iu2Var.d(), str14), true);
                                        String str15 = n43Var7.c.a;
                                        d83Var = new d83(i35, str14, iB, iu2.b(new File(new File(iu2Var.d(), str15), String.valueOf((int) iu2.b(new File(iu2Var.d(), str15), true))), true), n43Var7.b, n43Var7.c.b, o43Var4.f, o43Var4.a, o43Var4.c, autoCloseInputStreamA2);
                                        break loop9;
                                    }
                                    i5 = 0;
                                }
                                i31 = i32;
                            }
                        }
                        i29 = i30;
                    }
                    if (d83Var != null) {
                        u43Var.a();
                        return d83Var;
                    }
                    u43Var.a();
                    return o03Var;
                }
            }
            u43Var2.a();
            return i93Var;
        } catch (Throwable th2) {
            th = th2;
            u43Var = u43Var2;
        }
        u43Var.a();
        throw th;
    }

    public final boolean b(n43 n43Var, o43 o43Var) {
        l43 l43Var = n43Var.c;
        String str = l43Var.a;
        int i = n43Var.b;
        long j = l43Var.b;
        String str2 = o43Var.a;
        zm2 zm2Var = z83.h;
        iu2 iu2Var = this.b;
        iu2Var.getClass();
        File file = new File(new File(new File(new File(iu2Var.c(i, str, j), "_slices"), "_metadata"), str2), "checkpoint.dat");
        if (file.exists()) {
            try {
                FileInputStream fileInputStream = new FileInputStream(file);
                try {
                    Properties properties = new Properties();
                    properties.load(fileInputStream);
                    fileInputStream.close();
                    if (properties.getProperty("fileStatus") == null) {
                        zm2Var.b("Slice checkpoint file corrupt while checking if extraction finished.", new Object[0]);
                        return false;
                    }
                    if (Integer.parseInt(properties.getProperty("fileStatus")) == 4) {
                        return true;
                    }
                } catch (Throwable th) {
                    try {
                        fileInputStream.close();
                    } catch (Throwable unused) {
                    }
                    throw th;
                }
            } catch (IOException e2) {
                zm2Var.b("Could not read checkpoint while checking if extraction finished. %s", e2);
                return false;
            }
        }
        return false;
    }
}
