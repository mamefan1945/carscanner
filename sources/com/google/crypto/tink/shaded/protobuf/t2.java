package com.google.crypto.tink.shaded.protobuf;

import defpackage.ab;
import defpackage.br1;
import defpackage.cs;
import defpackage.ee1;
import defpackage.hw1;
import defpackage.ji2;
import defpackage.ki;
import defpackage.ki2;
import defpackage.l92;
import defpackage.my1;
import defpackage.o92;
import defpackage.ov0;
import defpackage.p11;
import defpackage.p5;
import defpackage.p92;
import defpackage.qf;
import defpackage.rs0;
import defpackage.s61;
import defpackage.t31;
import defpackage.ui2;
import defpackage.v20;
import defpackage.wi1;
import defpackage.x92;
import defpackage.yq0;
import java.io.IOException;
import java.lang.reflect.Field;
import java.security.AccessController;
import java.util.Arrays;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t2 implements br1 {
    public static final int[] p = new int[0];
    public static final Unsafe q;
    public final int[] a;
    public final Object[] b;
    public final int c;
    public final int d;
    public final MessageLite e;
    public final boolean f;
    public final boolean g;
    public final int[] h;
    public final int i;
    public final int j;
    public final s61 k;
    public final rs0 l;
    public final q3 m;
    public final p1 n;
    public final ov0 o;

    static {
        Unsafe unsafe;
        try {
            unsafe = (Unsafe) AccessController.doPrivileged(new l92((byte) 0));
        } catch (Throwable unused) {
            unsafe = null;
        }
        q = unsafe;
    }

    public t2(int[] iArr, Object[] objArr, int i, int i2, MessageLite messageLite, int[] iArr2, int i3, int i4, s61 s61Var, rs0 rs0Var, q3 q3Var, p1 p1Var, ov0 ov0Var) {
        this.a = iArr;
        this.b = objArr;
        this.c = i;
        this.d = i2;
        this.g = messageLite instanceof GeneratedMessageLite;
        this.f = p1Var != null && (messageLite instanceof GeneratedMessageLite.ExtendableMessage);
        this.h = iArr2;
        this.i = i3;
        this.j = i4;
        this.k = s61Var;
        this.l = rs0Var;
        this.m = q3Var;
        this.n = p1Var;
        this.e = messageLite;
        this.o = ov0Var;
    }

    /* JADX WARN: Code duplicated, block: B:124:0x026d  */
    /* JADX WARN: Code duplicated, block: B:126:0x0273  */
    /* JADX WARN: Code duplicated, block: B:129:0x028b  */
    /* JADX WARN: Code duplicated, block: B:130:0x028e  */
    /* JADX WARN: Code duplicated, block: B:167:0x0346  */
    /* JADX WARN: Code duplicated, block: B:182:0x0390  */
    /* JADX WARN: Code duplicated, block: B:185:0x039a  */
    /* JADX WARN: Code duplicated, block: B:188:0x03a7  */
    public static t2 B(wi1 wi1Var, s61 s61Var, rs0 rs0Var, q3 q3Var, p1 p1Var, ov0 ov0Var) {
        int i;
        int iCharAt;
        int i2;
        int i3;
        int i4;
        int[] iArr;
        int i5;
        int i6;
        int i7;
        int i8;
        char cCharAt;
        int i9;
        char cCharAt2;
        int i10;
        char cCharAt3;
        int i11;
        char cCharAt4;
        int i12;
        char cCharAt5;
        int i13;
        char cCharAt6;
        int i14;
        char cCharAt7;
        int i15;
        char cCharAt8;
        int i16;
        int i17;
        int i18;
        int i19;
        int i20;
        int i21;
        int iObjectFieldOffset;
        int iObjectFieldOffset2;
        int i22;
        int i23;
        int iObjectFieldOffset3;
        Field fieldK;
        char cCharAt9;
        int i24;
        int i25;
        int i26;
        int i27;
        Object obj;
        Field fieldK2;
        int i28;
        Object obj2;
        Field fieldK3;
        int i29;
        char cCharAt10;
        int i30;
        int i31;
        char cCharAt11;
        int i32;
        char cCharAt12;
        int i33;
        char cCharAt13;
        if (!(wi1Var instanceof wi1)) {
            ui2.a();
            return null;
        }
        String str = wi1Var.b;
        int length = str.length();
        char c = 55296;
        if (str.charAt(0) >= 55296) {
            int i34 = 1;
            while (true) {
                i = i34 + 1;
                if (str.charAt(i34) < 55296) {
                    break;
                }
                i34 = i;
            }
        } else {
            i = 1;
        }
        int i35 = i + 1;
        int iCharAt2 = str.charAt(i);
        if (iCharAt2 >= 55296) {
            int i36 = iCharAt2 & 8191;
            int i37 = 13;
            while (true) {
                i33 = i35 + 1;
                cCharAt13 = str.charAt(i35);
                if (cCharAt13 < 55296) {
                    break;
                }
                i36 |= (cCharAt13 & 8191) << i37;
                i37 += 13;
                i35 = i33;
            }
            iCharAt2 = i36 | (cCharAt13 << i37);
            i35 = i33;
        }
        if (iCharAt2 == 0) {
            i3 = 0;
            i6 = 0;
            iCharAt = 0;
            i2 = 0;
            i5 = 0;
            i7 = 0;
            iArr = p;
            i4 = 0;
        } else {
            int i38 = i35 + 1;
            int iCharAt3 = str.charAt(i35);
            if (iCharAt3 >= 55296) {
                int i39 = iCharAt3 & 8191;
                int i40 = 13;
                while (true) {
                    i15 = i38 + 1;
                    cCharAt8 = str.charAt(i38);
                    if (cCharAt8 < 55296) {
                        break;
                    }
                    i39 |= (cCharAt8 & 8191) << i40;
                    i40 += 13;
                    i38 = i15;
                }
                iCharAt3 = i39 | (cCharAt8 << i40);
                i38 = i15;
            }
            int i41 = i38 + 1;
            int iCharAt4 = str.charAt(i38);
            if (iCharAt4 >= 55296) {
                int i42 = iCharAt4 & 8191;
                int i43 = 13;
                while (true) {
                    i14 = i41 + 1;
                    cCharAt7 = str.charAt(i41);
                    if (cCharAt7 < 55296) {
                        break;
                    }
                    i42 |= (cCharAt7 & 8191) << i43;
                    i43 += 13;
                    i41 = i14;
                }
                iCharAt4 = i42 | (cCharAt7 << i43);
                i41 = i14;
            }
            int i44 = i41 + 1;
            int iCharAt5 = str.charAt(i41);
            if (iCharAt5 >= 55296) {
                int i45 = iCharAt5 & 8191;
                int i46 = 13;
                while (true) {
                    i13 = i44 + 1;
                    cCharAt6 = str.charAt(i44);
                    if (cCharAt6 < 55296) {
                        break;
                    }
                    i45 |= (cCharAt6 & 8191) << i46;
                    i46 += 13;
                    i44 = i13;
                }
                iCharAt5 = i45 | (cCharAt6 << i46);
                i44 = i13;
            }
            int i47 = i44 + 1;
            int iCharAt6 = str.charAt(i44);
            if (iCharAt6 >= 55296) {
                int i48 = iCharAt6 & 8191;
                int i49 = 13;
                while (true) {
                    i12 = i47 + 1;
                    cCharAt5 = str.charAt(i47);
                    if (cCharAt5 < 55296) {
                        break;
                    }
                    i48 |= (cCharAt5 & 8191) << i49;
                    i49 += 13;
                    i47 = i12;
                }
                iCharAt6 = i48 | (cCharAt5 << i49);
                i47 = i12;
            }
            int i50 = i47 + 1;
            iCharAt = str.charAt(i47);
            if (iCharAt >= 55296) {
                int i51 = iCharAt & 8191;
                int i52 = 13;
                while (true) {
                    i11 = i50 + 1;
                    cCharAt4 = str.charAt(i50);
                    if (cCharAt4 < 55296) {
                        break;
                    }
                    i51 |= (cCharAt4 & 8191) << i52;
                    i52 += 13;
                    i50 = i11;
                }
                iCharAt = i51 | (cCharAt4 << i52);
                i50 = i11;
            }
            int i53 = i50 + 1;
            int iCharAt7 = str.charAt(i50);
            if (iCharAt7 >= 55296) {
                int i54 = iCharAt7 & 8191;
                int i55 = 13;
                while (true) {
                    i10 = i53 + 1;
                    cCharAt3 = str.charAt(i53);
                    if (cCharAt3 < 55296) {
                        break;
                    }
                    i54 |= (cCharAt3 & 8191) << i55;
                    i55 += 13;
                    i53 = i10;
                }
                iCharAt7 = i54 | (cCharAt3 << i55);
                i53 = i10;
            }
            int i56 = i53 + 1;
            int iCharAt8 = str.charAt(i53);
            if (iCharAt8 >= 55296) {
                int i57 = iCharAt8 & 8191;
                int i58 = 13;
                while (true) {
                    i9 = i56 + 1;
                    cCharAt2 = str.charAt(i56);
                    if (cCharAt2 < 55296) {
                        break;
                    }
                    i57 |= (cCharAt2 & 8191) << i58;
                    i58 += 13;
                    i56 = i9;
                }
                iCharAt8 = i57 | (cCharAt2 << i58);
                i56 = i9;
            }
            int i59 = i56 + 1;
            int iCharAt9 = str.charAt(i56);
            if (iCharAt9 >= 55296) {
                int i60 = iCharAt9 & 8191;
                int i61 = 13;
                while (true) {
                    i8 = i59 + 1;
                    cCharAt = str.charAt(i59);
                    if (cCharAt < 55296) {
                        break;
                    }
                    i60 |= (cCharAt & 8191) << i61;
                    i61 += 13;
                    i59 = i8;
                }
                iCharAt9 = i60 | (cCharAt << i61);
                i59 = i8;
            }
            int[] iArr2 = new int[iCharAt9 + iCharAt7 + iCharAt8];
            int i62 = (iCharAt3 * 2) + iCharAt4;
            int i63 = iCharAt7;
            i2 = iCharAt5;
            i3 = i63;
            i4 = iCharAt3;
            i35 = i59;
            iArr = iArr2;
            i5 = iCharAt6;
            i6 = i62;
            i7 = iCharAt9;
        }
        Object[] objArr = wi1Var.c;
        Class<?> cls = wi1Var.a.getClass();
        int[] iArr3 = new int[iCharAt * 3];
        Object[] objArr2 = new Object[iCharAt * 2];
        int i64 = i7 + i3;
        int i65 = i64;
        int i66 = i7;
        int i67 = 0;
        int i68 = 0;
        while (i35 < length) {
            int i69 = i35 + 1;
            int iCharAt10 = str.charAt(i35);
            if (iCharAt10 >= c) {
                int i70 = iCharAt10 & 8191;
                int i71 = i69;
                int i72 = 13;
                while (true) {
                    i32 = i71 + 1;
                    cCharAt12 = str.charAt(i71);
                    if (cCharAt12 < c) {
                        break;
                    }
                    i70 |= (cCharAt12 & 8191) << i72;
                    i72 += 13;
                    i71 = i32;
                }
                iCharAt10 = i70 | (cCharAt12 << i72);
                i16 = i32;
            } else {
                i16 = i69;
            }
            int i73 = i16 + 1;
            int iCharAt11 = str.charAt(i16);
            if (iCharAt11 >= c) {
                int i74 = iCharAt11 & 8191;
                int i75 = i73;
                int i76 = 13;
                while (true) {
                    i31 = i75 + 1;
                    cCharAt11 = str.charAt(i75);
                    i17 = length;
                    if (cCharAt11 < 55296) {
                        break;
                    }
                    i74 |= (cCharAt11 & 8191) << i76;
                    i76 += 13;
                    i75 = i31;
                    length = i17;
                }
                iCharAt11 = i74 | (cCharAt11 << i76);
                i18 = i31;
            } else {
                i17 = length;
                i18 = i73;
            }
            int i77 = iCharAt11 & p11.ACTION_MASK;
            int i78 = iCharAt10;
            if ((iCharAt11 & 1024) != 0) {
                iArr[i67] = i68;
                i67++;
            }
            int[] iArr4 = iArr3;
            Unsafe unsafe = q;
            if (i77 >= 51) {
                int i79 = i18 + 1;
                int iCharAt12 = str.charAt(i18);
                if (iCharAt12 >= 55296) {
                    int i80 = iCharAt12 & 8191;
                    int i81 = i79;
                    int i82 = 13;
                    while (true) {
                        i29 = i81 + 1;
                        cCharAt10 = str.charAt(i81);
                        i30 = i80;
                        if (cCharAt10 < 55296) {
                            break;
                        }
                        i80 = i30 | ((cCharAt10 & 8191) << i82);
                        i82 += 13;
                        i81 = i29;
                    }
                    iCharAt12 = i30 | (cCharAt10 << i82);
                    i25 = i29;
                } else {
                    i25 = i79;
                }
                int i83 = iCharAt12;
                int i84 = i77 - 51;
                int i85 = i25;
                if (i84 == 9 || i84 == 17) {
                    i26 = i6 + 1;
                    objArr2[((i68 / 3) * 2) + 1] = objArr[i6];
                } else {
                    if (i84 == 12 && (wi1Var.a().equals(ProtoSyntax.PROTO2) || (iCharAt11 & 2048) != 0)) {
                        i26 = i6 + 1;
                        objArr2[((i68 / 3) * 2) + 1] = objArr[i6];
                    }
                    i27 = i83 * 2;
                    obj = objArr[i27];
                    if (obj instanceof Field) {
                        fieldK2 = (Field) obj;
                    } else {
                        fieldK2 = K(cls, (String) obj);
                        objArr[i27] = fieldK2;
                    }
                    i19 = i64;
                    int i86 = i6;
                    iObjectFieldOffset3 = (int) unsafe.objectFieldOffset(fieldK2);
                    i28 = i27 + 1;
                    obj2 = objArr[i28];
                    if (obj2 instanceof Field) {
                        fieldK3 = (Field) obj2;
                    } else {
                        fieldK3 = K(cls, (String) obj2);
                        objArr[i28] = fieldK3;
                    }
                    iObjectFieldOffset2 = (int) unsafe.objectFieldOffset(fieldK3);
                    i6 = i86;
                    i22 = i85;
                    i23 = 0;
                    i20 = i4;
                }
                i6 = i26;
                i27 = i83 * 2;
                obj = objArr[i27];
                if (obj instanceof Field) {
                    fieldK2 = (Field) obj;
                } else {
                    fieldK2 = K(cls, (String) obj);
                    objArr[i27] = fieldK2;
                }
                i19 = i64;
                int i87 = i6;
                iObjectFieldOffset3 = (int) unsafe.objectFieldOffset(fieldK2);
                i28 = i27 + 1;
                obj2 = objArr[i28];
                if (obj2 instanceof Field) {
                    fieldK3 = (Field) obj2;
                } else {
                    fieldK3 = K(cls, (String) obj2);
                    objArr[i28] = fieldK3;
                }
                iObjectFieldOffset2 = (int) unsafe.objectFieldOffset(fieldK3);
                i6 = i87;
                i22 = i85;
                i23 = 0;
                i20 = i4;
            } else {
                i19 = i64;
                int i88 = i6 + 1;
                Field fieldK4 = K(cls, (String) objArr[i6]);
                if (i77 == 9 || i77 == 17) {
                    i20 = i4;
                    objArr2[((i68 / 3) * 2) + 1] = fieldK4.getType();
                } else {
                    if (i77 == 27 || i77 == 49) {
                        i20 = i4;
                        i24 = i6 + 2;
                        objArr2[((i68 / 3) * 2) + 1] = objArr[i88];
                    } else if (i77 == 12 || i77 == 30 || i77 == 44) {
                        i20 = i4;
                        if (wi1Var.a() == ProtoSyntax.PROTO2 || (iCharAt11 & 2048) != 0) {
                            i24 = i6 + 2;
                            objArr2[((i68 / 3) * 2) + 1] = objArr[i88];
                        }
                        iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldK4);
                        if ((iCharAt11 & 4096) != 0 || i77 > 17) {
                            iObjectFieldOffset2 = 1048575;
                            i22 = i18;
                            i23 = 0;
                        } else {
                            int i89 = i18 + 1;
                            int iCharAt13 = str.charAt(i18);
                            if (iCharAt13 >= 55296) {
                                int i90 = iCharAt13 & 8191;
                                int i91 = 13;
                                while (true) {
                                    i22 = i89 + 1;
                                    cCharAt9 = str.charAt(i89);
                                    if (cCharAt9 < 55296) {
                                        break;
                                    }
                                    i90 |= (cCharAt9 & 8191) << i91;
                                    i91 += 13;
                                    i89 = i22;
                                }
                                iCharAt13 = i90 | (cCharAt9 << i91);
                            } else {
                                i22 = i89;
                            }
                            int i92 = (iCharAt13 / 32) + (i20 * 2);
                            Object obj3 = objArr[i92];
                            if (obj3 instanceof Field) {
                                fieldK = (Field) obj3;
                            } else {
                                fieldK = K(cls, (String) obj3);
                                objArr[i92] = fieldK;
                            }
                            iObjectFieldOffset2 = (int) unsafe.objectFieldOffset(fieldK);
                            i23 = iCharAt13 % 32;
                        }
                        if (i77 >= 18 || i77 > 49) {
                            i6 = i21;
                            iObjectFieldOffset3 = iObjectFieldOffset;
                        } else {
                            iArr[i65] = iObjectFieldOffset;
                            i6 = i21;
                            iObjectFieldOffset3 = iObjectFieldOffset;
                            i65++;
                        }
                    } else {
                        if (i77 == 50) {
                            int i93 = i66 + 1;
                            iArr[i66] = i68;
                            int i94 = (i68 / 3) * 2;
                            int i95 = i6 + 2;
                            objArr2[i94] = objArr[i88];
                            if ((iCharAt11 & 2048) != 0) {
                                i21 = i6 + 3;
                                objArr2[i94 + 1] = objArr[i95];
                                i20 = i4;
                                i66 = i93;
                            } else {
                                i21 = i95;
                                i66 = i93;
                                i20 = i4;
                            }
                        } else {
                            i20 = i4;
                        }
                        iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldK4);
                        if ((iCharAt11 & 4096) != 0) {
                            iObjectFieldOffset2 = 1048575;
                            i22 = i18;
                            i23 = 0;
                        } else {
                            iObjectFieldOffset2 = 1048575;
                            i22 = i18;
                            i23 = 0;
                        }
                        if (i77 >= 18) {
                            i6 = i21;
                            iObjectFieldOffset3 = iObjectFieldOffset;
                        } else {
                            i6 = i21;
                            iObjectFieldOffset3 = iObjectFieldOffset;
                        }
                    }
                    i21 = i24;
                    iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldK4);
                    if ((iCharAt11 & 4096) != 0) {
                        iObjectFieldOffset2 = 1048575;
                        i22 = i18;
                        i23 = 0;
                    } else {
                        iObjectFieldOffset2 = 1048575;
                        i22 = i18;
                        i23 = 0;
                    }
                    if (i77 >= 18) {
                        i6 = i21;
                        iObjectFieldOffset3 = iObjectFieldOffset;
                    } else {
                        i6 = i21;
                        iObjectFieldOffset3 = iObjectFieldOffset;
                    }
                }
                i21 = i88;
                iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldK4);
                if ((iCharAt11 & 4096) != 0) {
                    iObjectFieldOffset2 = 1048575;
                    i22 = i18;
                    i23 = 0;
                } else {
                    iObjectFieldOffset2 = 1048575;
                    i22 = i18;
                    i23 = 0;
                }
                if (i77 >= 18) {
                    i6 = i21;
                    iObjectFieldOffset3 = iObjectFieldOffset;
                } else {
                    i6 = i21;
                    iObjectFieldOffset3 = iObjectFieldOffset;
                }
            }
            int i96 = i68 + 1;
            iArr4[i68] = i78;
            int i97 = i68 + 2;
            String str2 = str;
            iArr4[i96] = ((iCharAt11 & 512) != 0 ? 536870912 : 0) | ((iCharAt11 & 256) != 0 ? 268435456 : 0) | ((iCharAt11 & 2048) != 0 ? Integer.MIN_VALUE : 0) | (i77 << 20) | iObjectFieldOffset3;
            i68 += 3;
            iArr4[i97] = (i23 << 20) | iObjectFieldOffset2;
            str = str2;
            i4 = i20;
            length = i17;
            i35 = i22;
            iArr3 = iArr4;
            i64 = i19;
            c = 55296;
        }
        MessageLite messageLite = wi1Var.a;
        wi1Var.a();
        return new t2(iArr3, objArr2, i2, i5, messageLite, iArr, i7, i64, s61Var, rs0Var, q3Var, p1Var, ov0Var);
    }

    public static long C(int i) {
        return i & 1048575;
    }

    public static int D(long j, Object obj) {
        return ((Integer) p92.l(j, obj)).intValue();
    }

    public static long E(long j, Object obj) {
        return ((Long) p92.l(j, obj)).longValue();
    }

    public static Field K(Class cls, String str) {
        try {
            return cls.getDeclaredField(str);
        } catch (NoSuchFieldException unused) {
            Field[] declaredFields = cls.getDeclaredFields();
            for (Field field : declaredFields) {
                if (str.equals(field.getName())) {
                    return field;
                }
            }
            StringBuilder sbV = defpackage.b2.v("Field ", str, " for ");
            sbV.append(cls.getName());
            sbV.append(" not found. Known fields are ");
            sbV.append(Arrays.toString(declaredFields));
            throw new RuntimeException(sbV.toString());
        }
    }

    public static int Q(int i) {
        return (i & 267386880) >>> 20;
    }

    public static void T(int i, Object obj, ki2 ki2Var) {
        if (obj instanceof String) {
            ((y) ki2Var).a.writeString(i, (String) obj);
        } else {
            ((y) ki2Var).a(i, (ByteString) obj);
        }
    }

    public static void l(Object obj) {
        if (u(obj)) {
            return;
        }
        v20.k(obj, "Mutating immutable message: ");
    }

    public static int m(byte[] bArr, int i, int i2, WireFormat.FieldType fieldType, Class cls, ab abVar) throws InvalidProtocolBufferException {
        switch (s2.a[fieldType.ordinal()]) {
            case 1:
                int iT = e.t(bArr, i, abVar);
                abVar.object1 = Boolean.valueOf(abVar.long1 != 0);
                return iT;
            case 2:
                return e.a(bArr, i, abVar);
            case 3:
                abVar.object1 = Double.valueOf(Double.longBitsToDouble(e.c(i, bArr)));
                return i + 8;
            case 4:
            case 5:
                abVar.object1 = Integer.valueOf(e.b(i, bArr));
                return i + 4;
            case 6:
            case 7:
                abVar.object1 = Long.valueOf(e.c(i, bArr));
                return i + 8;
            case 8:
                abVar.object1 = Float.valueOf(Float.intBitsToFloat(e.b(i, bArr)));
                return i + 4;
            case 9:
            case 10:
            case 11:
                int iR = e.r(bArr, i, abVar);
                abVar.object1 = Integer.valueOf(abVar.int1);
                return iR;
            case 12:
            case 13:
                int iT2 = e.t(bArr, i, abVar);
                abVar.object1 = Long.valueOf(abVar.long1);
                return iT2;
            case 14:
                return e.e(ee1.c.a(cls), bArr, i, i2, abVar);
            case 15:
                int iR2 = e.r(bArr, i, abVar);
                abVar.object1 = Integer.valueOf(CodedInputStream.decodeZigZag32(abVar.int1));
                return iR2;
            case 16:
                int iT3 = e.t(bArr, i, abVar);
                abVar.object1 = Long.valueOf(CodedInputStream.decodeZigZag64(abVar.long1));
                return iT3;
            case 17:
                int iR3 = e.r(bArr, i, abVar);
                int i3 = abVar.int1;
                if (i3 < 0) {
                    throw InvalidProtocolBufferException.f();
                }
                if (i3 == 0) {
                    abVar.object1 = "";
                    return iR3;
                }
                abVar.object1 = x92.a.e(iR3, i3, bArr);
                return iR3 + i3;
            default:
                t31.b("unsupported field type.");
                return 0;
        }
    }

    public static UnknownFieldSetLite r(Object obj) {
        GeneratedMessageLite generatedMessageLite = (GeneratedMessageLite) obj;
        UnknownFieldSetLite unknownFieldSetLite = generatedMessageLite.unknownFields;
        if (unknownFieldSetLite != UnknownFieldSetLite.getDefaultInstance()) {
            return unknownFieldSetLite;
        }
        UnknownFieldSetLite unknownFieldSetLiteE = UnknownFieldSetLite.e();
        generatedMessageLite.unknownFields = unknownFieldSetLiteE;
        return unknownFieldSetLiteE;
    }

    public static boolean u(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj instanceof GeneratedMessageLite) {
            return ((GeneratedMessageLite) obj).g();
        }
        return true;
    }

    public final Object A(int i, int i2, Object obj) {
        br1 br1VarQ = q(i2);
        if (!v(i, i2, obj)) {
            return br1VarQ.j();
        }
        Object object = q.getObject(obj, R(i2) & 1048575);
        if (u(object)) {
            return object;
        }
        Object objJ = br1VarQ.j();
        if (object != null) {
            br1VarQ.a(objJ, object);
        }
        return objJ;
    }

    /*  JADX ERROR: Type inference failed
        jadx.core.utils.exceptions.JadxOverflowException: Type inference error: updates count limit reached with updateSeq = 41221. Try increasing type updates limit count.
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:79)
        */
    public final int F(java.lang.Object r36, byte[] r37, int r38, int r4, int r40, defpackage.ab r41) throws com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException {
        /*
            Method dump skipped, instruction units count: 4122
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: com.google.crypto.tink.shaded.protobuf.t2.F(java.lang.Object, byte[], int, int, int, ab):int");
    }

    public final void G(Object obj, long j, r rVar, br1 br1Var, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException.InvalidWireTypeException {
        int tag;
        Internal.ProtobufList protobufListA = ((m2) this.l).a(j, obj);
        CodedInputStream codedInputStream = rVar.a;
        if (WireFormat.getTagWireType(rVar.b) != 3) {
            throw InvalidProtocolBufferException.d();
        }
        int i = rVar.b;
        do {
            Object objJ = br1Var.j();
            rVar.b(objJ, br1Var, extensionRegistryLite);
            br1Var.b(objJ);
            protobufListA.add(objJ);
            if (codedInputStream.isAtEnd() || rVar.d != 0) {
                return;
            } else {
                tag = codedInputStream.readTag();
            }
        } while (tag == i);
        rVar.d = tag;
    }

    public final void H(Object obj, int i, r rVar, br1 br1Var, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException {
        int tag;
        Internal.ProtobufList protobufListA = ((m2) this.l).a(i & 1048575, obj);
        CodedInputStream codedInputStream = rVar.a;
        if (WireFormat.getTagWireType(rVar.b) != 2) {
            throw InvalidProtocolBufferException.d();
        }
        int i2 = rVar.b;
        do {
            Object objJ = br1Var.j();
            rVar.c(objJ, br1Var, extensionRegistryLite);
            br1Var.b(objJ);
            protobufListA.add(objJ);
            if (codedInputStream.isAtEnd() || rVar.d != 0) {
                return;
            } else {
                tag = codedInputStream.readTag();
            }
        } while (tag == i2);
        rVar.d = tag;
    }

    public final void I(int i, r rVar, Object obj) throws InvalidProtocolBufferException.InvalidWireTypeException {
        CodedInputStream codedInputStream = rVar.a;
        if ((536870912 & i) != 0) {
            rVar.x(2);
            p92.t(i & 1048575, obj, codedInputStream.readStringRequireUtf8());
        } else if (!this.g) {
            p92.t(i & 1048575, obj, rVar.e());
        } else {
            rVar.x(2);
            p92.t(i & 1048575, obj, codedInputStream.readString());
        }
    }

    public final void J(int i, r rVar, Object obj) throws InvalidProtocolBufferException.InvalidWireTypeException {
        boolean z = (536870912 & i) != 0;
        rs0 rs0Var = this.l;
        if (z) {
            rVar.t(((m2) rs0Var).a(i & 1048575, obj), true);
        } else {
            rVar.t(((m2) rs0Var).a(i & 1048575, obj), false);
        }
    }

    public final void L(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j = 1048575 & i2;
        if (j == 1048575) {
            return;
        }
        p92.r(obj, j, (1 << (i2 >>> 20)) | p92.j(j, obj));
    }

    public final void M(int i, int i2, Object obj) {
        p92.r(obj, this.a[i2 + 2] & 1048575, i);
    }

    public final int N(int i, int i2) {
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

    public final void O(int i, Object obj, Object obj2) {
        q.putObject(obj, R(i) & 1048575, obj2);
        L(i, obj);
    }

    public final void P(Object obj, int i, int i2, Object obj2) {
        q.putObject(obj, R(i2) & 1048575, obj2);
        M(i, i2, obj);
    }

    public final int R(int i) {
        return this.a[i + 1];
    }

    public final void S(ki2 ki2Var, int i, Object obj, int i2) {
        if (obj != null) {
            Object objP = p(i2);
            this.o.getClass();
            q2 q2Var = ((MapEntryLite) objP).a;
            MapFieldLite mapFieldLite = (MapFieldLite) obj;
            y yVar = (y) ki2Var;
            CodedOutputStream codedOutputStream = yVar.a;
            CodedOutputStream codedOutputStream2 = yVar.a;
            if (!codedOutputStream.b) {
                for (Map.Entry entry : mapFieldLite.entrySet()) {
                    codedOutputStream.writeTag(i, 2);
                    codedOutputStream.writeUInt32NoTag(MapEntryLite.a(q2Var, entry.getKey(), entry.getValue()));
                    MapEntryLite.c(codedOutputStream, q2Var, entry.getKey(), entry.getValue());
                }
                return;
            }
            int i3 = 0;
            switch (x.a[q2Var.keyType.ordinal()]) {
                case 1:
                    Boolean bool = Boolean.FALSE;
                    V v = mapFieldLite.get(bool);
                    if (v != 0) {
                        codedOutputStream2.writeTag(i, 2);
                        codedOutputStream2.writeUInt32NoTag(MapEntryLite.a(q2Var, bool, v));
                        MapEntryLite.c(codedOutputStream2, q2Var, bool, v);
                    }
                    Boolean bool2 = Boolean.TRUE;
                    V v2 = mapFieldLite.get(bool2);
                    if (v2 != 0) {
                        codedOutputStream2.writeTag(i, 2);
                        codedOutputStream2.writeUInt32NoTag(MapEntryLite.a(q2Var, bool2, v2));
                        MapEntryLite.c(codedOutputStream2, q2Var, bool2, v2);
                    }
                    break;
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                    int size = mapFieldLite.size();
                    int[] iArr = new int[size];
                    Iterator it = mapFieldLite.keySet().iterator();
                    int i4 = 0;
                    while (it.hasNext()) {
                        iArr[i4] = ((Integer) it.next()).intValue();
                        i4++;
                    }
                    Arrays.sort(iArr);
                    while (i3 < size) {
                        int i5 = iArr[i3];
                        V v3 = mapFieldLite.get(Integer.valueOf(i5));
                        codedOutputStream.writeTag(i, 2);
                        codedOutputStream.writeUInt32NoTag(MapEntryLite.a(q2Var, Integer.valueOf(i5), v3));
                        MapEntryLite.c(codedOutputStream, q2Var, Integer.valueOf(i5), v3);
                        i3++;
                    }
                    break;
                case 7:
                case 8:
                case 9:
                case 10:
                case 11:
                    int size2 = mapFieldLite.size();
                    long[] jArr = new long[size2];
                    Iterator it2 = mapFieldLite.keySet().iterator();
                    int i6 = 0;
                    while (it2.hasNext()) {
                        jArr[i6] = ((Long) it2.next()).longValue();
                        i6++;
                    }
                    Arrays.sort(jArr);
                    while (i3 < size2) {
                        long j = jArr[i3];
                        V v4 = mapFieldLite.get(Long.valueOf(j));
                        codedOutputStream.writeTag(i, 2);
                        codedOutputStream.writeUInt32NoTag(MapEntryLite.a(q2Var, Long.valueOf(j), v4));
                        MapEntryLite.c(codedOutputStream, q2Var, Long.valueOf(j), v4);
                        i3++;
                    }
                    break;
                case 12:
                    int size3 = mapFieldLite.size();
                    String[] strArr = new String[size3];
                    Iterator it3 = mapFieldLite.keySet().iterator();
                    int i7 = 0;
                    while (it3.hasNext()) {
                        strArr[i7] = (String) it3.next();
                        i7++;
                    }
                    Arrays.sort(strArr);
                    while (i3 < size3) {
                        String str = strArr[i3];
                        V v5 = mapFieldLite.get(str);
                        codedOutputStream.writeTag(i, 2);
                        codedOutputStream.writeUInt32NoTag(MapEntryLite.a(q2Var, str, v5));
                        MapEntryLite.c(codedOutputStream, q2Var, str, v5);
                        i3++;
                    }
                    break;
                default:
                    cs.a(q2Var.keyType, "does not support key type: ");
                    break;
            }
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:9:0x0022  */
    @Override // defpackage.br1
    public final void a(Object obj, Object obj2) {
        Object obj3;
        l(obj);
        obj2.getClass();
        int i = 0;
        while (true) {
            int[] iArr = this.a;
            if (i >= iArr.length) {
                Object obj4 = obj;
                d3.l(this.m, obj4, obj2);
                if (this.f) {
                    ((r1) this.n).getClass();
                    FieldSet<b2> fieldSet = ((GeneratedMessageLite.ExtendableMessage) obj2).extensions;
                    if (fieldSet.a.isEmpty()) {
                        return;
                    }
                    ((GeneratedMessageLite.ExtendableMessage) obj4).k().e(fieldSet);
                    return;
                }
                return;
            }
            int iR = R(i);
            long j = 1048575 & iR;
            int i2 = iArr[i];
            switch (Q(iR)) {
                case 0:
                    if (!s(i, obj2)) {
                        obj3 = obj;
                    } else {
                        o92 o92Var = p92.c;
                        obj3 = obj;
                        o92Var.n(obj3, j, o92Var.g(j, obj2));
                        L(i, obj3);
                    }
                    break;
                case 1:
                    if (s(i, obj2)) {
                        o92 o92Var2 = p92.c;
                        o92Var2.o(obj, j, o92Var2.h(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 2:
                    if (s(i, obj2)) {
                        p92.s(obj, j, p92.k(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 3:
                    if (s(i, obj2)) {
                        p92.s(obj, j, p92.k(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 4:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 5:
                    if (s(i, obj2)) {
                        p92.s(obj, j, p92.k(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 6:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 7:
                    if (s(i, obj2)) {
                        o92 o92Var3 = p92.c;
                        o92Var3.k(obj, j, o92Var3.d(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 8:
                    if (s(i, obj2)) {
                        p92.t(j, obj, p92.l(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 9:
                    x(i, obj, obj2);
                    obj3 = obj;
                    break;
                case 10:
                    if (s(i, obj2)) {
                        p92.t(j, obj, p92.l(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 11:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 12:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 13:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 14:
                    if (s(i, obj2)) {
                        p92.s(obj, j, p92.k(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 15:
                    if (s(i, obj2)) {
                        p92.r(obj, j, p92.j(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 16:
                    if (s(i, obj2)) {
                        p92.s(obj, j, p92.k(j, obj2));
                        L(i, obj);
                    }
                    obj3 = obj;
                    break;
                case 17:
                    x(i, obj, obj2);
                    obj3 = obj;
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
                    ((m2) this.l).getClass();
                    Internal.ProtobufList protobufListMutableCopyWithCapacity = (Internal.ProtobufList) p92.l(j, obj);
                    Internal.ProtobufList protobufList = (Internal.ProtobufList) p92.l(j, obj2);
                    int size = protobufListMutableCopyWithCapacity.size();
                    int size2 = protobufList.size();
                    if (size > 0 && size2 > 0) {
                        if (!protobufListMutableCopyWithCapacity.isModifiable()) {
                            protobufListMutableCopyWithCapacity = protobufListMutableCopyWithCapacity.mutableCopyWithCapacity(size2 + size);
                        }
                        protobufListMutableCopyWithCapacity.addAll(protobufList);
                    }
                    if (size > 0) {
                        protobufList = protobufListMutableCopyWithCapacity;
                    }
                    p92.t(j, obj, protobufList);
                    obj3 = obj;
                    break;
                case 50:
                    Class cls = d3.a;
                    Object objL = p92.l(j, obj);
                    Object objL2 = p92.l(j, obj2);
                    this.o.getClass();
                    p92.t(j, obj, ov0.a(objL, objL2));
                    obj3 = obj;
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
                    if (v(i2, i, obj2)) {
                        p92.t(j, obj, p92.l(j, obj2));
                        M(i2, i, obj);
                    }
                    obj3 = obj;
                    break;
                case 60:
                    y(i, obj, obj2);
                    obj3 = obj;
                    break;
                case 61:
                case 62:
                case 63:
                case 64:
                case 65:
                case 66:
                case 67:
                    if (v(i2, i, obj2)) {
                        p92.t(j, obj, p92.l(j, obj2));
                        M(i2, i, obj);
                    }
                    obj3 = obj;
                    break;
                case 68:
                    y(i, obj, obj2);
                    obj3 = obj;
                    break;
                default:
                    obj3 = obj;
                    break;
            }
            i += 3;
            obj = obj3;
        }
    }

    /* JADX WARN: Code duplicated, block: B:25:0x0079  */
    /* JADX WARN: Code duplicated, block: B:27:0x007f  */
    /* JADX WARN: Code duplicated, block: B:40:0x008a A[SYNTHETIC] */
    @Override // defpackage.br1
    public final void b(Object obj) {
        if (u(obj)) {
            if (obj instanceof GeneratedMessageLite) {
                GeneratedMessageLite generatedMessageLite = (GeneratedMessageLite) obj;
                generatedMessageLite.c(Integer.MAX_VALUE);
                generatedMessageLite.memoizedHashCode = 0;
                generatedMessageLite.h();
            }
            int[] iArr = this.a;
            int length = iArr.length;
            for (int i = 0; i < length; i += 3) {
                int iR = R(i);
                long j = 1048575 & iR;
                int iQ = Q(iR);
                Unsafe unsafe = q;
                if (iQ != 9) {
                    if (iQ != 60 && iQ != 68) {
                        switch (iQ) {
                            case 17:
                                if (s(i, obj)) {
                                    q(i).b(unsafe.getObject(obj, j));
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
                                ((m2) this.l).getClass();
                                ((Internal.ProtobufList) p92.l(j, obj)).makeImmutable();
                                break;
                            case 50:
                                Object object = unsafe.getObject(obj, j);
                                if (object != null) {
                                    this.o.getClass();
                                    ((MapFieldLite) object).makeImmutable();
                                    unsafe.putObject(obj, j, object);
                                }
                                break;
                        }
                    } else if (v(iArr[i], i, obj)) {
                        q(i).b(unsafe.getObject(obj, j));
                    }
                } else if (s(i, obj)) {
                    q(i).b(unsafe.getObject(obj, j));
                }
            }
            ((r3) this.m).getClass();
            ((GeneratedMessageLite) obj).unknownFields.makeImmutable();
            if (this.f) {
                ((r1) this.n).getClass();
                ((GeneratedMessageLite.ExtendableMessage) obj).extensions.makeImmutable();
            }
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:100:0x02f3  */
    /* JADX WARN: Code duplicated, block: B:101:0x0302  */
    /* JADX WARN: Code duplicated, block: B:102:0x0311  */
    /* JADX WARN: Code duplicated, block: B:103:0x0320  */
    /* JADX WARN: Code duplicated, block: B:104:0x032f  */
    /* JADX WARN: Code duplicated, block: B:105:0x033e  */
    /* JADX WARN: Code duplicated, block: B:106:0x034d  */
    /* JADX WARN: Code duplicated, block: B:107:0x035c  */
    /* JADX WARN: Code duplicated, block: B:108:0x036b  */
    /* JADX WARN: Code duplicated, block: B:109:0x037a  */
    /* JADX WARN: Code duplicated, block: B:110:0x0389  */
    /* JADX WARN: Code duplicated, block: B:111:0x0398  */
    /* JADX WARN: Code duplicated, block: B:112:0x03a7  */
    /* JADX WARN: Code duplicated, block: B:113:0x03ba  */
    /* JADX WARN: Code duplicated, block: B:114:0x03c9  */
    /* JADX WARN: Code duplicated, block: B:115:0x03d8  */
    /* JADX WARN: Code duplicated, block: B:116:0x03e7  */
    /* JADX WARN: Code duplicated, block: B:117:0x03f6  */
    /* JADX WARN: Code duplicated, block: B:118:0x0405  */
    /* JADX WARN: Code duplicated, block: B:119:0x0414  */
    /* JADX WARN: Code duplicated, block: B:120:0x0423  */
    /* JADX WARN: Code duplicated, block: B:121:0x0432  */
    /* JADX WARN: Code duplicated, block: B:122:0x0441  */
    /* JADX WARN: Code duplicated, block: B:124:0x0447  */
    /* JADX WARN: Code duplicated, block: B:125:0x0459  */
    /* JADX WARN: Code duplicated, block: B:127:0x045f  */
    /* JADX WARN: Code duplicated, block: B:128:0x046f  */
    /* JADX WARN: Code duplicated, block: B:130:0x0475  */
    /* JADX WARN: Code duplicated, block: B:131:0x0485  */
    /* JADX WARN: Code duplicated, block: B:133:0x048b  */
    /* JADX WARN: Code duplicated, block: B:134:0x049b  */
    /* JADX WARN: Code duplicated, block: B:136:0x04a1  */
    /* JADX WARN: Code duplicated, block: B:137:0x04b1  */
    /* JADX WARN: Code duplicated, block: B:139:0x04b7  */
    /* JADX WARN: Code duplicated, block: B:140:0x04c7  */
    /* JADX WARN: Code duplicated, block: B:142:0x04cd  */
    /* JADX WARN: Code duplicated, block: B:143:0x04dd  */
    /* JADX WARN: Code duplicated, block: B:145:0x04e3  */
    /* JADX WARN: Code duplicated, block: B:146:0x04f3  */
    /* JADX WARN: Code duplicated, block: B:148:0x04f9  */
    /* JADX WARN: Code duplicated, block: B:149:0x050b  */
    /* JADX WARN: Code duplicated, block: B:151:0x0511  */
    /* JADX WARN: Code duplicated, block: B:152:0x051c  */
    /* JADX WARN: Code duplicated, block: B:154:0x0522  */
    /* JADX WARN: Code duplicated, block: B:155:0x0534  */
    /* JADX WARN: Code duplicated, block: B:157:0x053a  */
    /* JADX WARN: Code duplicated, block: B:158:0x0548  */
    /* JADX WARN: Code duplicated, block: B:160:0x054e  */
    /* JADX WARN: Code duplicated, block: B:161:0x055b  */
    /* JADX WARN: Code duplicated, block: B:163:0x0561  */
    /* JADX WARN: Code duplicated, block: B:164:0x056e  */
    /* JADX WARN: Code duplicated, block: B:166:0x0574  */
    /* JADX WARN: Code duplicated, block: B:167:0x0583  */
    /* JADX WARN: Code duplicated, block: B:169:0x0589  */
    /* JADX WARN: Code duplicated, block: B:170:0x0596  */
    /* JADX WARN: Code duplicated, block: B:172:0x059c  */
    /* JADX WARN: Code duplicated, block: B:173:0x05ad  */
    /* JADX WARN: Code duplicated, block: B:175:0x05b3  */
    /* JADX WARN: Code duplicated, block: B:187:0x05fe  */
    /* JADX WARN: Code duplicated, block: B:210:0x067d  */
    /* JADX WARN: Code duplicated, block: B:211:0x0684  */
    /* JADX WARN: Code duplicated, block: B:213:0x068a  */
    /* JADX WARN: Code duplicated, block: B:214:0x0699  */
    /* JADX WARN: Code duplicated, block: B:216:0x069f  */
    /* JADX WARN: Code duplicated, block: B:217:0x06ac  */
    /* JADX WARN: Code duplicated, block: B:219:0x06b2  */
    /* JADX WARN: Code duplicated, block: B:21:0x007f  */
    /* JADX WARN: Code duplicated, block: B:220:0x06bf  */
    /* JADX WARN: Code duplicated, block: B:222:0x06c5  */
    /* JADX WARN: Code duplicated, block: B:223:0x06d2  */
    /* JADX WARN: Code duplicated, block: B:225:0x06d8  */
    /* JADX WARN: Code duplicated, block: B:226:0x06e5  */
    /* JADX WARN: Code duplicated, block: B:228:0x06eb  */
    /* JADX WARN: Code duplicated, block: B:229:0x06f8  */
    /* JADX WARN: Code duplicated, block: B:231:0x06fe  */
    /* JADX WARN: Code duplicated, block: B:232:0x070c  */
    /* JADX WARN: Code duplicated, block: B:234:0x0712  */
    /* JADX WARN: Code duplicated, block: B:235:0x0720  */
    /* JADX WARN: Code duplicated, block: B:237:0x0726  */
    /* JADX WARN: Code duplicated, block: B:238:0x0736  */
    /* JADX WARN: Code duplicated, block: B:240:0x073c  */
    /* JADX WARN: Code duplicated, block: B:241:0x0745  */
    /* JADX WARN: Code duplicated, block: B:243:0x074b  */
    /* JADX WARN: Code duplicated, block: B:244:0x075f  */
    /* JADX WARN: Code duplicated, block: B:246:0x0765  */
    /* JADX WARN: Code duplicated, block: B:247:0x0771  */
    /* JADX WARN: Code duplicated, block: B:249:0x0777  */
    /* JADX WARN: Code duplicated, block: B:250:0x0783  */
    /* JADX WARN: Code duplicated, block: B:252:0x0789  */
    /* JADX WARN: Code duplicated, block: B:253:0x0795  */
    /* JADX WARN: Code duplicated, block: B:255:0x079b  */
    /* JADX WARN: Code duplicated, block: B:256:0x07a9  */
    /* JADX WARN: Code duplicated, block: B:258:0x07af  */
    /* JADX WARN: Code duplicated, block: B:259:0x07bb  */
    /* JADX WARN: Code duplicated, block: B:261:0x07c1  */
    /* JADX WARN: Code duplicated, block: B:262:0x07d5  */
    /* JADX WARN: Code duplicated, block: B:264:0x07db  */
    /* JADX WARN: Code duplicated, block: B:265:0x07ef  */
    /* JADX WARN: Code duplicated, block: B:266:0x07f8  */
    /* JADX WARN: Code duplicated, block: B:267:0x0809  */
    /* JADX WARN: Code duplicated, block: B:268:0x0818  */
    /* JADX WARN: Code duplicated, block: B:269:0x0827  */
    /* JADX WARN: Code duplicated, block: B:270:0x0836  */
    /* JADX WARN: Code duplicated, block: B:271:0x0845  */
    /* JADX WARN: Code duplicated, block: B:272:0x0854  */
    /* JADX WARN: Code duplicated, block: B:273:0x0863  */
    /* JADX WARN: Code duplicated, block: B:274:0x0872  */
    /* JADX WARN: Code duplicated, block: B:275:0x0881  */
    /* JADX WARN: Code duplicated, block: B:276:0x0890  */
    /* JADX WARN: Code duplicated, block: B:277:0x089f  */
    /* JADX WARN: Code duplicated, block: B:278:0x08ae  */
    /* JADX WARN: Code duplicated, block: B:279:0x08bd  */
    /* JADX WARN: Code duplicated, block: B:280:0x08cc  */
    /* JADX WARN: Code duplicated, block: B:281:0x08db  */
    /* JADX WARN: Code duplicated, block: B:284:0x08f0  */
    /* JADX WARN: Code duplicated, block: B:285:0x08ff  */
    /* JADX WARN: Code duplicated, block: B:286:0x090e  */
    /* JADX WARN: Code duplicated, block: B:287:0x091d  */
    /* JADX WARN: Code duplicated, block: B:288:0x092c  */
    /* JADX WARN: Code duplicated, block: B:289:0x093b  */
    /* JADX WARN: Code duplicated, block: B:290:0x094a  */
    /* JADX WARN: Code duplicated, block: B:291:0x095d  */
    /* JADX WARN: Code duplicated, block: B:292:0x096c  */
    /* JADX WARN: Code duplicated, block: B:294:0x097e  */
    /* JADX WARN: Code duplicated, block: B:295:0x098d  */
    /* JADX WARN: Code duplicated, block: B:296:0x099c  */
    /* JADX WARN: Code duplicated, block: B:297:0x09ab  */
    /* JADX WARN: Code duplicated, block: B:298:0x09ba  */
    /* JADX WARN: Code duplicated, block: B:299:0x09c9  */
    /* JADX WARN: Code duplicated, block: B:300:0x09d8  */
    /* JADX WARN: Code duplicated, block: B:301:0x09e7  */
    /* JADX WARN: Code duplicated, block: B:303:0x09f2  */
    /* JADX WARN: Code duplicated, block: B:304:0x0a02  */
    /* JADX WARN: Code duplicated, block: B:306:0x0a0d  */
    /* JADX WARN: Code duplicated, block: B:307:0x0a1b  */
    /* JADX WARN: Code duplicated, block: B:309:0x0a26  */
    /* JADX WARN: Code duplicated, block: B:310:0x0a34  */
    /* JADX WARN: Code duplicated, block: B:312:0x0a3f  */
    /* JADX WARN: Code duplicated, block: B:313:0x0a4d  */
    /* JADX WARN: Code duplicated, block: B:315:0x0a58  */
    /* JADX WARN: Code duplicated, block: B:316:0x0a66  */
    /* JADX WARN: Code duplicated, block: B:318:0x0a71  */
    /* JADX WARN: Code duplicated, block: B:319:0x0a7f  */
    /* JADX WARN: Code duplicated, block: B:321:0x0a8a  */
    /* JADX WARN: Code duplicated, block: B:322:0x0a98  */
    /* JADX WARN: Code duplicated, block: B:324:0x0aa3  */
    /* JADX WARN: Code duplicated, block: B:325:0x0ab1  */
    /* JADX WARN: Code duplicated, block: B:327:0x0abc  */
    /* JADX WARN: Code duplicated, block: B:328:0x0acc  */
    /* JADX WARN: Code duplicated, block: B:330:0x0ad7  */
    /* JADX WARN: Code duplicated, block: B:331:0x0ae0  */
    /* JADX WARN: Code duplicated, block: B:333:0x0aeb  */
    /* JADX WARN: Code duplicated, block: B:334:0x0afb  */
    /* JADX WARN: Code duplicated, block: B:336:0x0b06  */
    /* JADX WARN: Code duplicated, block: B:337:0x0b12  */
    /* JADX WARN: Code duplicated, block: B:339:0x0b1d  */
    /* JADX WARN: Code duplicated, block: B:340:0x0b29  */
    /* JADX WARN: Code duplicated, block: B:342:0x0b34  */
    /* JADX WARN: Code duplicated, block: B:343:0x0b40  */
    /* JADX WARN: Code duplicated, block: B:345:0x0b4b  */
    /* JADX WARN: Code duplicated, block: B:346:0x0b58  */
    /* JADX WARN: Code duplicated, block: B:348:0x0b63  */
    /* JADX WARN: Code duplicated, block: B:349:0x0b6e  */
    /* JADX WARN: Code duplicated, block: B:351:0x0b79  */
    /* JADX WARN: Code duplicated, block: B:352:0x0b88  */
    /* JADX WARN: Code duplicated, block: B:354:0x0b93  */
    /* JADX WARN: Code duplicated, block: B:35:0x00b9  */
    /* JADX WARN: Code duplicated, block: B:366:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:368:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:370:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:372:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:374:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:376:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:378:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:37:0x00bf  */
    /* JADX WARN: Code duplicated, block: B:380:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:382:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:384:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:386:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:388:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:38:0x00d1  */
    /* JADX WARN: Code duplicated, block: B:390:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:392:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:394:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:396:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:398:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:400:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:40:0x00d7  */
    /* JADX WARN: Code duplicated, block: B:41:0x00e7  */
    /* JADX WARN: Code duplicated, block: B:435:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:437:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:439:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:43:0x00ed  */
    /* JADX WARN: Code duplicated, block: B:441:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:443:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:445:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:447:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:449:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:44:0x00fd  */
    /* JADX WARN: Code duplicated, block: B:451:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:453:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:455:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:457:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:459:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:461:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:463:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:465:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:467:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:469:0x05c3 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:46:0x0103  */
    /* JADX WARN: Code duplicated, block: B:470:0x05c3 A[DONT_GENERATE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:47:0x0113  */
    /* JADX WARN: Code duplicated, block: B:488:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:490:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:492:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:494:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:496:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:498:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:49:0x0119  */
    /* JADX WARN: Code duplicated, block: B:500:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:502:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:504:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:506:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:508:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:50:0x0129  */
    /* JADX WARN: Code duplicated, block: B:510:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:512:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:514:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:516:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:518:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:520:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:522:0x0ba1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:52:0x012f  */
    /* JADX WARN: Code duplicated, block: B:53:0x013f  */
    /* JADX WARN: Code duplicated, block: B:55:0x0145  */
    /* JADX WARN: Code duplicated, block: B:56:0x0155  */
    /* JADX WARN: Code duplicated, block: B:58:0x015b  */
    /* JADX WARN: Code duplicated, block: B:59:0x016b  */
    /* JADX WARN: Code duplicated, block: B:61:0x0171  */
    /* JADX WARN: Code duplicated, block: B:62:0x0183  */
    /* JADX WARN: Code duplicated, block: B:64:0x0189  */
    /* JADX WARN: Code duplicated, block: B:65:0x0194  */
    /* JADX WARN: Code duplicated, block: B:67:0x019a  */
    /* JADX WARN: Code duplicated, block: B:68:0x01b0  */
    /* JADX WARN: Code duplicated, block: B:70:0x01b6  */
    /* JADX WARN: Code duplicated, block: B:71:0x01c4  */
    /* JADX WARN: Code duplicated, block: B:73:0x01ca  */
    /* JADX WARN: Code duplicated, block: B:74:0x01d8  */
    /* JADX WARN: Code duplicated, block: B:76:0x01de  */
    /* JADX WARN: Code duplicated, block: B:77:0x01ec  */
    /* JADX WARN: Code duplicated, block: B:79:0x01f2  */
    /* JADX WARN: Code duplicated, block: B:80:0x0202  */
    /* JADX WARN: Code duplicated, block: B:82:0x0208  */
    /* JADX WARN: Code duplicated, block: B:83:0x0216  */
    /* JADX WARN: Code duplicated, block: B:85:0x021c  */
    /* JADX WARN: Code duplicated, block: B:86:0x0232  */
    /* JADX WARN: Code duplicated, block: B:88:0x0238  */
    /* JADX WARN: Code duplicated, block: B:89:0x024e  */
    /* JADX WARN: Code duplicated, block: B:90:0x0259  */
    /* JADX WARN: Code duplicated, block: B:91:0x026c  */
    /* JADX WARN: Code duplicated, block: B:92:0x027b  */
    /* JADX WARN: Code duplicated, block: B:93:0x028a  */
    /* JADX WARN: Code duplicated, block: B:94:0x0299  */
    /* JADX WARN: Code duplicated, block: B:95:0x02a8  */
    /* JADX WARN: Code duplicated, block: B:96:0x02b7  */
    /* JADX WARN: Code duplicated, block: B:97:0x02c6  */
    /* JADX WARN: Code duplicated, block: B:98:0x02d5  */
    /* JADX WARN: Code duplicated, block: B:99:0x02e4  */
    @Override // defpackage.br1
    public final void c(MessageLite messageLite, ki2 ki2Var) {
        Map.Entry entry;
        Iterator it;
        int i;
        Map.Entry entry2;
        int i2;
        int[] iArr;
        long j;
        int i3;
        boolean z;
        Iterator it2;
        Map.Entry entry3;
        t2 t2Var = this;
        boolean z2 = t2Var.f;
        q3 q3Var = t2Var.m;
        int[] iArr2 = t2Var.a;
        ((y) ki2Var).getClass();
        ji2 ji2Var = ji2.ASCENDING;
        ji2 ji2Var2 = ji2.DESCENDING;
        p1 p1Var = t2Var.n;
        int i4 = 1048575;
        boolean z3 = true;
        if (ji2Var == ji2Var2) {
            ((r3) q3Var).getClass();
            ((GeneratedMessageLite) messageLite).unknownFields.writeTo(ki2Var);
            if (z2) {
                ((r1) p1Var).getClass();
                FieldSet<b2> fieldSet = ((GeneratedMessageLite.ExtendableMessage) messageLite).extensions;
                if (fieldSet.a.isEmpty()) {
                    it2 = null;
                    entry3 = null;
                } else {
                    e3 e3Var = fieldSet.a;
                    if (e3Var.isEmpty()) {
                        it2 = Collections.emptyIterator();
                    } else {
                        boolean z4 = fieldSet.c;
                        hw1 hw1Var = e3Var.f;
                        if (z4) {
                            if (hw1Var == null) {
                                e3Var.f = new hw1(e3Var);
                            }
                            it2 = new yq0(e3Var.f.iterator());
                        } else {
                            if (hw1Var == null) {
                                e3Var.f = new hw1(e3Var);
                            }
                            it2 = e3Var.f.iterator();
                        }
                    }
                    entry3 = (Map.Entry) it2.next();
                }
            } else {
                it2 = null;
                entry3 = null;
            }
            for (int length = iArr2.length - 3; length >= 0; length -= 3) {
                int iR = t2Var.R(length);
                int i5 = iArr2[length];
                while (entry3 != null) {
                    ((r1) p1Var).getClass();
                    if (((b2) entry3.getKey()).b > i5) {
                        p1Var.d(ki2Var, entry3);
                        entry3 = it2.hasNext() ? (Map.Entry) it2.next() : null;
                    } else {
                        switch (Q(iR)) {
                            case 0:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeDouble(i5, p92.c.g(iR & 1048575, messageLite));
                                }
                                break;
                            case 1:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeFloat(i5, p92.c.h(iR & 1048575, messageLite));
                                }
                                break;
                            case 2:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).f(i5, p92.k(iR & 1048575, messageLite));
                                }
                                break;
                            case 3:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeUInt64(i5, p92.k(iR & 1048575, messageLite));
                                }
                                break;
                            case 4:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).e(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 5:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).c(i5, p92.k(iR & 1048575, messageLite));
                                }
                                break;
                            case 6:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).b(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 7:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeBool(i5, p92.c.d(iR & 1048575, messageLite));
                                }
                                break;
                            case 8:
                                if (t2Var.s(length, messageLite)) {
                                    T(i5, p92.l(iR & 1048575, messageLite), ki2Var);
                                }
                                break;
                            case 9:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).g(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                                }
                                break;
                            case 10:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a(i5, (ByteString) p92.l(iR & 1048575, messageLite));
                                }
                                break;
                            case 11:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeUInt32(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 12:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeEnum(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 13:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeSFixed32(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 14:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeSFixed64(i5, p92.k(iR & 1048575, messageLite));
                                }
                                break;
                            case 15:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeSInt32(i5, p92.j(iR & 1048575, messageLite));
                                }
                                break;
                            case 16:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).a.writeSInt64(i5, p92.k(iR & 1048575, messageLite));
                                }
                                break;
                            case 17:
                                if (t2Var.s(length, messageLite)) {
                                    ((y) ki2Var).d(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                                }
                                break;
                            case 18:
                                d3.q(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 19:
                                d3.u(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 20:
                                d3.x(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 21:
                                d3.F(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 22:
                                d3.w(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 23:
                                d3.t(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 24:
                                d3.s(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 25:
                                d3.o(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 26:
                                d3.D(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var);
                                break;
                            case 27:
                                d3.y(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, t2Var.q(length));
                                break;
                            case 28:
                                d3.p(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var);
                                break;
                            case 29:
                                d3.E(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 30:
                                d3.r(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 31:
                                d3.z(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 32:
                                d3.A(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 33:
                                d3.B(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 34:
                                d3.C(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                                break;
                            case 35:
                                d3.q(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 36:
                                d3.u(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 37:
                                d3.x(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 38:
                                d3.F(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 39:
                                d3.w(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 40:
                                d3.t(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 41:
                                d3.s(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 42:
                                d3.o(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 43:
                                d3.E(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 44:
                                d3.r(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 45:
                                d3.z(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 46:
                                d3.A(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 47:
                                d3.B(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 48:
                                d3.C(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                                break;
                            case 49:
                                d3.v(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, t2Var.q(length));
                                break;
                            case 50:
                                t2Var.S(ki2Var, i5, p92.l(iR & 1048575, messageLite), length);
                                break;
                            case 51:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeDouble(i5, ((Double) p92.l(iR & 1048575, messageLite)).doubleValue());
                                }
                                break;
                            case 52:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeFloat(i5, ((Float) p92.l(iR & 1048575, messageLite)).floatValue());
                                }
                                break;
                            case 53:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).f(i5, E(iR & 1048575, messageLite));
                                }
                                break;
                            case 54:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeUInt64(i5, E(iR & 1048575, messageLite));
                                }
                                break;
                            case 55:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).e(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 56:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).c(i5, E(iR & 1048575, messageLite));
                                }
                                break;
                            case 57:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).b(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 58:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeBool(i5, ((Boolean) p92.l(iR & 1048575, messageLite)).booleanValue());
                                }
                                break;
                            case 59:
                                if (t2Var.v(i5, length, messageLite)) {
                                    T(i5, p92.l(iR & 1048575, messageLite), ki2Var);
                                }
                                break;
                            case 60:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).g(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                                }
                                break;
                            case 61:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a(i5, (ByteString) p92.l(iR & 1048575, messageLite));
                                }
                                break;
                            case 62:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeUInt32(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 63:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeEnum(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 64:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeSFixed32(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 65:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeSFixed64(i5, E(iR & 1048575, messageLite));
                                }
                                break;
                            case 66:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeSInt32(i5, D(iR & 1048575, messageLite));
                                }
                                break;
                            case 67:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).a.writeSInt64(i5, E(iR & 1048575, messageLite));
                                }
                                break;
                            case 68:
                                if (t2Var.v(i5, length, messageLite)) {
                                    ((y) ki2Var).d(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                                }
                                break;
                        }
                    }
                }
                switch (Q(iR)) {
                    case 0:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeDouble(i5, p92.c.g(iR & 1048575, messageLite));
                        }
                        break;
                    case 1:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeFloat(i5, p92.c.h(iR & 1048575, messageLite));
                        }
                        break;
                    case 2:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).f(i5, p92.k(iR & 1048575, messageLite));
                        }
                        break;
                    case 3:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeUInt64(i5, p92.k(iR & 1048575, messageLite));
                        }
                        break;
                    case 4:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).e(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 5:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).c(i5, p92.k(iR & 1048575, messageLite));
                        }
                        break;
                    case 6:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).b(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 7:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeBool(i5, p92.c.d(iR & 1048575, messageLite));
                        }
                        break;
                    case 8:
                        if (t2Var.s(length, messageLite)) {
                            T(i5, p92.l(iR & 1048575, messageLite), ki2Var);
                        }
                        break;
                    case 9:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).g(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                        }
                        break;
                    case 10:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a(i5, (ByteString) p92.l(iR & 1048575, messageLite));
                        }
                        break;
                    case 11:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeUInt32(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 12:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeEnum(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 13:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeSFixed32(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 14:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeSFixed64(i5, p92.k(iR & 1048575, messageLite));
                        }
                        break;
                    case 15:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeSInt32(i5, p92.j(iR & 1048575, messageLite));
                        }
                        break;
                    case 16:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).a.writeSInt64(i5, p92.k(iR & 1048575, messageLite));
                        }
                        break;
                    case 17:
                        if (t2Var.s(length, messageLite)) {
                            ((y) ki2Var).d(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                        }
                        break;
                    case 18:
                        d3.q(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 19:
                        d3.u(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 20:
                        d3.x(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 21:
                        d3.F(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 22:
                        d3.w(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 23:
                        d3.t(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 24:
                        d3.s(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 25:
                        d3.o(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 26:
                        d3.D(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var);
                        break;
                    case 27:
                        d3.y(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, t2Var.q(length));
                        break;
                    case 28:
                        d3.p(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var);
                        break;
                    case 29:
                        d3.E(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 30:
                        d3.r(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 31:
                        d3.z(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 32:
                        d3.A(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 33:
                        d3.B(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 34:
                        d3.C(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, false);
                        break;
                    case 35:
                        d3.q(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 36:
                        d3.u(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 37:
                        d3.x(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 38:
                        d3.F(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 39:
                        d3.w(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 40:
                        d3.t(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 41:
                        d3.s(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 42:
                        d3.o(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 43:
                        d3.E(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 44:
                        d3.r(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 45:
                        d3.z(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 46:
                        d3.A(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 47:
                        d3.B(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 48:
                        d3.C(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, true);
                        break;
                    case 49:
                        d3.v(iArr2[length], (List) p92.l(iR & 1048575, messageLite), ki2Var, t2Var.q(length));
                        break;
                    case 50:
                        t2Var.S(ki2Var, i5, p92.l(iR & 1048575, messageLite), length);
                        break;
                    case 51:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeDouble(i5, ((Double) p92.l(iR & 1048575, messageLite)).doubleValue());
                        }
                        break;
                    case 52:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeFloat(i5, ((Float) p92.l(iR & 1048575, messageLite)).floatValue());
                        }
                        break;
                    case 53:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).f(i5, E(iR & 1048575, messageLite));
                        }
                        break;
                    case 54:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeUInt64(i5, E(iR & 1048575, messageLite));
                        }
                        break;
                    case 55:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).e(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 56:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).c(i5, E(iR & 1048575, messageLite));
                        }
                        break;
                    case 57:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).b(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 58:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeBool(i5, ((Boolean) p92.l(iR & 1048575, messageLite)).booleanValue());
                        }
                        break;
                    case 59:
                        if (t2Var.v(i5, length, messageLite)) {
                            T(i5, p92.l(iR & 1048575, messageLite), ki2Var);
                        }
                        break;
                    case 60:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).g(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                        }
                        break;
                    case 61:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a(i5, (ByteString) p92.l(iR & 1048575, messageLite));
                        }
                        break;
                    case 62:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeUInt32(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 63:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeEnum(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 64:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeSFixed32(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 65:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeSFixed64(i5, E(iR & 1048575, messageLite));
                        }
                        break;
                    case 66:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeSInt32(i5, D(iR & 1048575, messageLite));
                        }
                        break;
                    case 67:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).a.writeSInt64(i5, E(iR & 1048575, messageLite));
                        }
                        break;
                    case 68:
                        if (t2Var.v(i5, length, messageLite)) {
                            ((y) ki2Var).d(i5, p92.l(iR & 1048575, messageLite), t2Var.q(length));
                        }
                        break;
                }
            }
            while (entry3 != null) {
                p1Var.d(ki2Var, entry3);
                entry3 = it2.hasNext() ? (Map.Entry) it2.next() : null;
            }
            return;
        }
        if (z2) {
            ((r1) p1Var).getClass();
            FieldSet<b2> fieldSet2 = ((GeneratedMessageLite.ExtendableMessage) messageLite).extensions;
            if (fieldSet2.a.isEmpty()) {
                entry = null;
                it = null;
            } else {
                Iterator it3 = fieldSet2.iterator();
                entry = (Map.Entry) it3.next();
                it = it3;
            }
        } else {
            entry = null;
            it = null;
        }
        int length2 = iArr2.length;
        Unsafe unsafe = q;
        int i6 = 1048575;
        int i7 = 0;
        int i8 = 0;
        while (i7 < length2) {
            int iR2 = t2Var.R(i7);
            int i9 = iArr2[i7];
            int iQ = Q(iR2);
            boolean z5 = z3;
            if (iQ <= 17) {
                int i10 = iArr2[i7 + 2];
                Map.Entry entry4 = entry;
                int i11 = i10 & i4;
                if (i11 != i6) {
                    i8 = i11 == i4 ? 0 : unsafe.getInt(messageLite, i11);
                    i6 = i11;
                } else {
                    i4 = i4;
                    i10 = i10;
                }
                int i12 = i6;
                i2 = (z5 ? 1 : 0) << (i10 >>> 20);
                i = i12;
                entry2 = entry4;
            } else {
                Map.Entry entry5 = entry;
                i4 = i4;
                i = i6;
                entry2 = entry5;
                i2 = 0;
            }
            while (entry2 != null) {
                ((r1) p1Var).getClass();
                if (((b2) entry2.getKey()).b <= i9) {
                    p1Var.d(ki2Var, entry2);
                    entry2 = it.hasNext() ? (Map.Entry) it.next() : null;
                } else {
                    int i13 = iR2 & i4;
                    q3 q3Var2 = q3Var;
                    iArr = iArr2;
                    j = i13;
                    switch (iQ) {
                        case 0:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeDouble(i9, p92.c.g(j, messageLite));
                            }
                            break;
                        case 1:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeFloat(i9, p92.c.h(j, messageLite));
                            }
                            break;
                        case 2:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).f(i9, unsafe.getLong(messageLite, j));
                            }
                            break;
                        case 3:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeUInt64(i9, unsafe.getLong(messageLite, j));
                            }
                            break;
                        case 4:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).e(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 5:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).c(i9, unsafe.getLong(messageLite, j));
                            }
                            break;
                        case 6:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).b(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 7:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeBool(i9, p92.c.d(j, messageLite));
                            }
                            break;
                        case 8:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                T(i9, unsafe.getObject(messageLite, j), ki2Var);
                            }
                            break;
                        case 9:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).g(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                            }
                            break;
                        case 10:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a(i9, (ByteString) unsafe.getObject(messageLite, j));
                            }
                            break;
                        case 11:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeUInt32(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 12:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeEnum(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 13:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeSFixed32(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 14:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeSFixed64(i9, unsafe.getLong(messageLite, j));
                            }
                            break;
                        case 15:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeSInt32(i9, unsafe.getInt(messageLite, j));
                            }
                            break;
                        case 16:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).a.writeSInt64(i9, unsafe.getLong(messageLite, j));
                            }
                            break;
                        case 17:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            if (t2Var.t(messageLite, i7, i, i3, i2)) {
                                ((y) ki2Var).d(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                            }
                            break;
                        case 18:
                            d3.q(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 19:
                            d3.u(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 20:
                            d3.x(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 21:
                            d3.F(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 22:
                            d3.w(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 23:
                            d3.t(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 24:
                            d3.s(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 25:
                            d3.o(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 26:
                            d3.D(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 27:
                            d3.y(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, t2Var.q(i7));
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 28:
                            d3.p(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 29:
                            z = false;
                            d3.E(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 30:
                            z = false;
                            d3.r(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 31:
                            z = false;
                            d3.z(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 32:
                            z = false;
                            d3.A(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 33:
                            z = false;
                            d3.B(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 34:
                            z = false;
                            d3.C(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                            i3 = i8;
                            break;
                        case 35:
                            d3.q(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 36:
                            d3.u(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 37:
                            d3.x(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 38:
                            d3.F(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 39:
                            d3.w(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 40:
                            d3.t(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 41:
                            d3.s(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 42:
                            d3.o(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 43:
                            d3.E(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 44:
                            d3.r(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 45:
                            d3.z(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 46:
                            d3.A(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 47:
                            d3.B(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 48:
                            d3.C(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 49:
                            d3.v(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, t2Var.q(i7));
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 50:
                            t2Var.S(ki2Var, i9, unsafe.getObject(messageLite, j), i7);
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 51:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeDouble(i9, ((Double) p92.l(j, messageLite)).doubleValue());
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 52:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeFloat(i9, ((Float) p92.l(j, messageLite)).floatValue());
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 53:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).f(i9, E(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 54:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeUInt64(i9, E(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 55:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).e(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 56:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).c(i9, E(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 57:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).b(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 58:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeBool(i9, ((Boolean) p92.l(j, messageLite)).booleanValue());
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 59:
                            if (t2Var.v(i9, i7, messageLite)) {
                                T(i9, unsafe.getObject(messageLite, j), ki2Var);
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 60:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).g(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 61:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a(i9, (ByteString) unsafe.getObject(messageLite, j));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 62:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeUInt32(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 63:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeEnum(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 64:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeSFixed32(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 65:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeSFixed64(i9, E(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 66:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeSInt32(i9, D(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 67:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).a.writeSInt64(i9, E(j, messageLite));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        case 68:
                            if (t2Var.v(i9, i7, messageLite)) {
                                ((y) ki2Var).d(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                            }
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                        default:
                            unsafe = unsafe;
                            i7 = i7;
                            i3 = i8;
                            break;
                    }
                    int i14 = i7 + 3;
                    i6 = i;
                    i8 = i3;
                    entry = entry2;
                    unsafe = unsafe;
                    q3Var = q3Var2;
                    i4 = i4;
                    iArr2 = iArr;
                    z3 = true;
                    i7 = i14;
                    t2Var = this;
                }
            }
            int i15 = iR2 & i4;
            q3 q3Var3 = q3Var;
            iArr = iArr2;
            j = i15;
            switch (iQ) {
                case 0:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeDouble(i9, p92.c.g(j, messageLite));
                    }
                    break;
                case 1:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeFloat(i9, p92.c.h(j, messageLite));
                    }
                    break;
                case 2:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).f(i9, unsafe.getLong(messageLite, j));
                    }
                    break;
                case 3:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeUInt64(i9, unsafe.getLong(messageLite, j));
                    }
                    break;
                case 4:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).e(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 5:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).c(i9, unsafe.getLong(messageLite, j));
                    }
                    break;
                case 6:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).b(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 7:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeBool(i9, p92.c.d(j, messageLite));
                    }
                    break;
                case 8:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        T(i9, unsafe.getObject(messageLite, j), ki2Var);
                    }
                    break;
                case 9:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).g(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                    }
                    break;
                case 10:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a(i9, (ByteString) unsafe.getObject(messageLite, j));
                    }
                    break;
                case 11:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeUInt32(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 12:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeEnum(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 13:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeSFixed32(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 14:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeSFixed64(i9, unsafe.getLong(messageLite, j));
                    }
                    break;
                case 15:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeSInt32(i9, unsafe.getInt(messageLite, j));
                    }
                    break;
                case 16:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).a.writeSInt64(i9, unsafe.getLong(messageLite, j));
                    }
                    break;
                case 17:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    if (t2Var.t(messageLite, i7, i, i3, i2)) {
                        ((y) ki2Var).d(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                    }
                    break;
                case 18:
                    d3.q(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 19:
                    d3.u(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 20:
                    d3.x(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 21:
                    d3.F(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 22:
                    d3.w(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 23:
                    d3.t(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 24:
                    d3.s(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 25:
                    d3.o(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 26:
                    d3.D(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 27:
                    d3.y(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, t2Var.q(i7));
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 28:
                    d3.p(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 29:
                    z = false;
                    d3.E(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 30:
                    z = false;
                    d3.r(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 31:
                    z = false;
                    d3.z(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 32:
                    z = false;
                    d3.A(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 33:
                    z = false;
                    d3.B(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 34:
                    z = false;
                    d3.C(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, false);
                    i3 = i8;
                    break;
                case 35:
                    d3.q(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 36:
                    d3.u(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 37:
                    d3.x(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 38:
                    d3.F(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 39:
                    d3.w(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 40:
                    d3.t(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 41:
                    d3.s(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 42:
                    d3.o(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 43:
                    d3.E(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 44:
                    d3.r(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 45:
                    d3.z(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 46:
                    d3.A(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 47:
                    d3.B(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 48:
                    d3.C(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, z5);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 49:
                    d3.v(iArr[i7], (List) unsafe.getObject(messageLite, j), ki2Var, t2Var.q(i7));
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 50:
                    t2Var.S(ki2Var, i9, unsafe.getObject(messageLite, j), i7);
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 51:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeDouble(i9, ((Double) p92.l(j, messageLite)).doubleValue());
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 52:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeFloat(i9, ((Float) p92.l(j, messageLite)).floatValue());
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 53:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).f(i9, E(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 54:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeUInt64(i9, E(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 55:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).e(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 56:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).c(i9, E(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 57:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).b(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 58:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeBool(i9, ((Boolean) p92.l(j, messageLite)).booleanValue());
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 59:
                    if (t2Var.v(i9, i7, messageLite)) {
                        T(i9, unsafe.getObject(messageLite, j), ki2Var);
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 60:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).g(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 61:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a(i9, (ByteString) unsafe.getObject(messageLite, j));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 62:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeUInt32(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 63:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeEnum(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 64:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeSFixed32(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 65:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeSFixed64(i9, E(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 66:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeSInt32(i9, D(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 67:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).a.writeSInt64(i9, E(j, messageLite));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                case 68:
                    if (t2Var.v(i9, i7, messageLite)) {
                        ((y) ki2Var).d(i9, unsafe.getObject(messageLite, j), t2Var.q(i7));
                    }
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
                default:
                    unsafe = unsafe;
                    i7 = i7;
                    i3 = i8;
                    break;
            }
            int i16 = i7 + 3;
            i6 = i;
            i8 = i3;
            entry = entry2;
            unsafe = unsafe;
            q3Var = q3Var3;
            i4 = i4;
            iArr2 = iArr;
            z3 = true;
            i7 = i16;
            t2Var = this;
        }
        q3 q3Var4 = q3Var;
        while (entry != null) {
            p1Var.d(ki2Var, entry);
            entry = it.hasNext() ? (Map.Entry) it.next() : null;
        }
        ((r3) q3Var4).getClass();
        ((GeneratedMessageLite) messageLite).unknownFields.writeTo(ki2Var);
    }

    @Override // defpackage.br1
    public final boolean d(Object obj) {
        int i;
        int i2;
        int i3 = 1048575;
        int i4 = 0;
        int i5 = 0;
        while (i5 < this.i) {
            int i6 = this.h[i5];
            int[] iArr = this.a;
            int i7 = iArr[i6];
            int iR = R(i6);
            int i8 = iArr[i6 + 2];
            int i9 = i8 & 1048575;
            int i10 = 1 << (i8 >>> 20);
            if (i9 != i3) {
                if (i9 != 1048575) {
                    i4 = q.getInt(obj, i9);
                }
                i2 = i4;
                i = i9;
            } else {
                int i11 = i4;
                i = i3;
                i2 = i11;
            }
            if ((268435456 & iR) == 0 || t(obj, i6, i, i2, i10)) {
                int iQ = Q(iR);
                if (iQ != 9 && iQ != 17) {
                    if (iQ != 27) {
                        if (iQ == 60 || iQ == 68) {
                            if (!v(i7, i6, obj) || q(i6).d(p92.l(iR & 1048575, obj))) {
                                i5++;
                                i3 = i;
                                i4 = i2;
                            }
                        } else if (iQ != 49) {
                            if (iQ != 50) {
                                continue;
                            } else {
                                Object objL = p92.l(iR & 1048575, obj);
                                this.o.getClass();
                                MapFieldLite mapFieldLite = (MapFieldLite) objL;
                                if (!mapFieldLite.isEmpty() && ((MapEntryLite) p(i6)).a.valueType.getJavaType() == WireFormat.JavaType.MESSAGE) {
                                    br1 br1VarA = null;
                                    for (Object obj2 : mapFieldLite.values()) {
                                        if (br1VarA == null) {
                                            br1VarA = ee1.c.a(obj2.getClass());
                                        }
                                        if (!br1VarA.d(obj2)) {
                                        }
                                    }
                                }
                            }
                            i5++;
                            i3 = i;
                            i4 = i2;
                        }
                    }
                    List list = (List) p92.l(iR & 1048575, obj);
                    if (list.isEmpty()) {
                        continue;
                    } else {
                        br1 br1VarQ = q(i6);
                        for (int i12 = 0; i12 < list.size(); i12++) {
                            if (br1VarQ.d(list.get(i12))) {
                            }
                        }
                    }
                    i5++;
                    i3 = i;
                    i4 = i2;
                } else if (!t(obj, i6, i, i2, i10) || q(i6).d(p92.l(iR & 1048575, obj))) {
                    i5++;
                    i3 = i;
                    i4 = i2;
                }
            }
            return false;
        }
        if (this.f) {
            ((r1) this.n).getClass();
            if (!((GeneratedMessageLite.ExtendableMessage) obj).extensions.isInitialized()) {
                return false;
            }
        }
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:13:0x003b  */
    @Override // defpackage.br1
    public final boolean e(GeneratedMessageLite generatedMessageLite, GeneratedMessageLite generatedMessageLite2) {
        int[] iArr = this.a;
        int length = iArr.length;
        int i = 0;
        while (true) {
            boolean zM = true;
            if (i < length) {
                int iR = R(i);
                long j = iR & 1048575;
                switch (Q(iR)) {
                    case 0:
                        if (!k(generatedMessageLite, generatedMessageLite2, i)) {
                            zM = false;
                        } else {
                            o92 o92Var = p92.c;
                            if (Double.doubleToLongBits(o92Var.g(j, generatedMessageLite)) != Double.doubleToLongBits(o92Var.g(j, generatedMessageLite2))) {
                                zM = false;
                            }
                        }
                        break;
                    case 1:
                        if (!k(generatedMessageLite, generatedMessageLite2, i)) {
                            zM = false;
                        } else {
                            o92 o92Var2 = p92.c;
                            if (Float.floatToIntBits(o92Var2.h(j, generatedMessageLite)) != Float.floatToIntBits(o92Var2.h(j, generatedMessageLite2))) {
                                zM = false;
                            }
                        }
                        break;
                    case 2:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.k(j, generatedMessageLite) != p92.k(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 3:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.k(j, generatedMessageLite) != p92.k(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 4:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 5:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.k(j, generatedMessageLite) != p92.k(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 6:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 7:
                        if (!k(generatedMessageLite, generatedMessageLite2, i)) {
                            zM = false;
                        } else {
                            o92 o92Var3 = p92.c;
                            if (o92Var3.d(j, generatedMessageLite) != o92Var3.d(j, generatedMessageLite2)) {
                                zM = false;
                            }
                        }
                        break;
                    case 8:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || !d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2))) {
                            zM = false;
                        }
                        break;
                    case 9:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || !d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2))) {
                            zM = false;
                        }
                        break;
                    case 10:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || !d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2))) {
                            zM = false;
                        }
                        break;
                    case 11:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 12:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 13:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 14:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.k(j, generatedMessageLite) != p92.k(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 15:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.j(j, generatedMessageLite) != p92.j(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 16:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || p92.k(j, generatedMessageLite) != p92.k(j, generatedMessageLite2)) {
                            zM = false;
                        }
                        break;
                    case 17:
                        if (!k(generatedMessageLite, generatedMessageLite2, i) || !d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2))) {
                            zM = false;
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
                        zM = d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2));
                        break;
                    case 50:
                        zM = d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2));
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
                        if (p92.j(j2, generatedMessageLite) != p92.j(j2, generatedMessageLite2) || !d3.m(p92.l(j, generatedMessageLite), p92.l(j, generatedMessageLite2))) {
                            zM = false;
                        }
                        break;
                }
                if (zM) {
                    i += 3;
                }
            } else {
                r3 r3Var = (r3) this.m;
                r3Var.getClass();
                UnknownFieldSetLite unknownFieldSetLite = generatedMessageLite.unknownFields;
                r3Var.getClass();
                if (unknownFieldSetLite.equals(generatedMessageLite2.unknownFields)) {
                    if (!this.f) {
                        return true;
                    }
                    r1 r1Var = (r1) this.n;
                    r1Var.getClass();
                    FieldSet<b2> fieldSet = ((GeneratedMessageLite.ExtendableMessage) generatedMessageLite).extensions;
                    r1Var.getClass();
                    return fieldSet.equals(((GeneratedMessageLite.ExtendableMessage) generatedMessageLite2).extensions);
                }
            }
        }
        return false;
    }

    @Override // defpackage.br1
    public final int f(GeneratedMessageLite generatedMessageLite) {
        int i;
        int iHashLong;
        int[] iArr = this.a;
        int length = iArr.length;
        int i2 = 0;
        for (int i3 = 0; i3 < length; i3 += 3) {
            int iR = R(i3);
            int i4 = iArr[i3];
            long j = 1048575 & iR;
            int iHashCode = 37;
            switch (Q(iR)) {
                case 0:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(Double.doubleToLongBits(p92.c.g(j, generatedMessageLite)));
                    i2 = iHashLong + i;
                    break;
                case 1:
                    i = i2 * 53;
                    iHashLong = Float.floatToIntBits(p92.c.h(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 2:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(p92.k(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 3:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(p92.k(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 4:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 5:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(p92.k(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 6:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 7:
                    i = i2 * 53;
                    iHashLong = Internal.hashBoolean(p92.c.d(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 8:
                    i = i2 * 53;
                    iHashLong = ((String) p92.l(j, generatedMessageLite)).hashCode();
                    i2 = iHashLong + i;
                    break;
                case 9:
                    Object objL = p92.l(j, generatedMessageLite);
                    if (objL != null) {
                        iHashCode = objL.hashCode();
                    }
                    i2 = (i2 * 53) + iHashCode;
                    break;
                case 10:
                    i = i2 * 53;
                    iHashLong = p92.l(j, generatedMessageLite).hashCode();
                    i2 = iHashLong + i;
                    break;
                case 11:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 12:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 13:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 14:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(p92.k(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 15:
                    i = i2 * 53;
                    iHashLong = p92.j(j, generatedMessageLite);
                    i2 = iHashLong + i;
                    break;
                case 16:
                    i = i2 * 53;
                    iHashLong = Internal.hashLong(p92.k(j, generatedMessageLite));
                    i2 = iHashLong + i;
                    break;
                case 17:
                    Object objL2 = p92.l(j, generatedMessageLite);
                    if (objL2 != null) {
                        iHashCode = objL2.hashCode();
                    }
                    i2 = (i2 * 53) + iHashCode;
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
                    i = i2 * 53;
                    iHashLong = p92.l(j, generatedMessageLite).hashCode();
                    i2 = iHashLong + i;
                    break;
                case 50:
                    i = i2 * 53;
                    iHashLong = p92.l(j, generatedMessageLite).hashCode();
                    i2 = iHashLong + i;
                    break;
                case 51:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(Double.doubleToLongBits(((Double) p92.l(j, generatedMessageLite)).doubleValue()));
                        i2 = iHashLong + i;
                    }
                    break;
                case 52:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Float.floatToIntBits(((Float) p92.l(j, generatedMessageLite)).floatValue());
                        i2 = iHashLong + i;
                    }
                    break;
                case 53:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(E(j, generatedMessageLite));
                        i2 = iHashLong + i;
                    }
                    break;
                case 54:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(E(j, generatedMessageLite));
                        i2 = iHashLong + i;
                    }
                    break;
                case 55:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 56:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(E(j, generatedMessageLite));
                        i2 = iHashLong + i;
                    }
                    break;
                case 57:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 58:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashBoolean(((Boolean) p92.l(j, generatedMessageLite)).booleanValue());
                        i2 = iHashLong + i;
                    }
                    break;
                case 59:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = ((String) p92.l(j, generatedMessageLite)).hashCode();
                        i2 = iHashLong + i;
                    }
                    break;
                case 60:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = p92.l(j, generatedMessageLite).hashCode();
                        i2 = iHashLong + i;
                    }
                    break;
                case 61:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = p92.l(j, generatedMessageLite).hashCode();
                        i2 = iHashLong + i;
                    }
                    break;
                case 62:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 63:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 64:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 65:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(E(j, generatedMessageLite));
                        i2 = iHashLong + i;
                    }
                    break;
                case 66:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = D(j, generatedMessageLite);
                        i2 = iHashLong + i;
                    }
                    break;
                case 67:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = Internal.hashLong(E(j, generatedMessageLite));
                        i2 = iHashLong + i;
                    }
                    break;
                case 68:
                    if (v(i4, i3, generatedMessageLite)) {
                        i = i2 * 53;
                        iHashLong = p92.l(j, generatedMessageLite).hashCode();
                        i2 = iHashLong + i;
                    }
                    break;
            }
        }
        ((r3) this.m).getClass();
        int iHashCode2 = generatedMessageLite.unknownFields.hashCode() + (i2 * 53);
        if (!this.f) {
            return iHashCode2;
        }
        ((r1) this.n).getClass();
        return ((GeneratedMessageLite.ExtendableMessage) generatedMessageLite).extensions.a.hashCode() + (iHashCode2 * 53);
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:284:0x0646 A[PHI: r0
  0x0646: PHI (r0v8 com.google.crypto.tink.shaded.protobuf.t2) = 
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v35 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
  (r0v1 com.google.crypto.tink.shaded.protobuf.t2)
 binds: [B:18:0x0050, B:282:0x063b, B:248:0x0597, B:228:0x053b, B:221:0x0515, B:138:0x032d, B:135:0x0313, B:132:0x02f9, B:129:0x02e3, B:126:0x02cd, B:123:0x02b7, B:120:0x029d, B:117:0x0283, B:114:0x026c, B:111:0x0257, B:108:0x0242, B:105:0x0229, B:102:0x0210, B:98:0x01f6, B:80:0x0178, B:77:0x016c, B:74:0x015c, B:71:0x014c, B:68:0x013c, B:65:0x0130, B:62:0x0124, B:59:0x0118, B:52:0x00f8, B:46:0x00d4, B:43:0x00c3, B:40:0x00b4, B:37:0x00a5, B:34:0x009a, B:31:0x008f, B:28:0x0080, B:25:0x0071, B:21:0x0059] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:84:0x0199  */
    @Override // defpackage.br1
    public final int g(AbstractMessageLite abstractMessageLite) {
        int i;
        int iComputeFloatSize;
        int iComputeLazyFieldSize;
        int iComputeTagSize;
        int size;
        int i2;
        int iComputeTagSize2;
        int iComputeTagSize3;
        int size2;
        int iComputeTagSize4;
        int iComputeUInt32SizeNoTag;
        int iComputeGroupSize;
        t2 t2Var = this;
        int i3 = 1048575;
        int i4 = 0;
        int i5 = 0;
        int iComputeDoubleSize = 0;
        int i6 = 1048575;
        while (true) {
            int[] iArr = t2Var.a;
            if (i4 >= iArr.length) {
                ((r3) t2Var.m).getClass();
                int serializedSize = ((GeneratedMessageLite) abstractMessageLite).unknownFields.getSerializedSize() + iComputeDoubleSize;
                if (!t2Var.f) {
                    return serializedSize;
                }
                ((r1) t2Var.n).getClass();
                return serializedSize + ((GeneratedMessageLite.ExtendableMessage) abstractMessageLite).extensions.getSerializedSize();
            }
            int iR = t2Var.R(i4);
            int iQ = Q(iR);
            int i7 = iArr[i4];
            int i8 = iArr[i4 + 2];
            int i9 = i8 & i3;
            Unsafe unsafe = q;
            if (iQ <= 17) {
                if (i9 != i6) {
                    i5 = i9 == i3 ? 0 : unsafe.getInt(abstractMessageLite, i9);
                    i6 = i9;
                }
                i = 1 << (i8 >>> 20);
            } else {
                i = 0;
            }
            long j = iR & i3;
            if (iQ >= FieldType.DOUBLE_LIST_PACKED.id()) {
                FieldType.SINT64_LIST_PACKED.id();
            }
            int i10 = iComputeDoubleSize;
            switch (iQ) {
                case 0:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeDoubleSize = CodedOutputStream.computeDoubleSize(i7, 0.0d) + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 1:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeFloatSize(i7, qf.HUE_RED);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 2:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeInt64Size(i7, unsafe.getLong(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 3:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeUInt64Size(i7, unsafe.getLong(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 4:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeInt32Size(i7, unsafe.getInt(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 5:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeFixed64Size(i7, 0L);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 6:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeFixed32Size(i7, 0);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 7:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeBoolSize(i7, true);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 8:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        Object object = unsafe.getObject(abstractMessageLite, j);
                        iComputeDoubleSize = (object instanceof ByteString ? CodedOutputStream.computeBytesSize(i7, (ByteString) object) : CodedOutputStream.computeStringSize(i7, (String) object)) + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 9:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        Object object2 = unsafe.getObject(abstractMessageLite, j);
                        br1 br1VarQ = t2Var.q(i4);
                        Class cls = d3.a;
                        iComputeLazyFieldSize = object2 instanceof LazyFieldLite ? CodedOutputStream.computeLazyFieldSize(i7, (LazyFieldLite) object2) : CodedOutputStream.computeMessageSize(i7, (MessageLite) object2, br1VarQ);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 10:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeBytesSize(i7, (ByteString) unsafe.getObject(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 11:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeUInt32Size(i7, unsafe.getInt(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 12:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeEnumSize(i7, unsafe.getInt(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 13:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeSFixed32Size(i7, 0);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 14:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeSFixed64Size(i7, 0L);
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 15:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeSInt32Size(i7, unsafe.getInt(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 16:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeFloatSize = CodedOutputStream.computeSInt64Size(i7, unsafe.getLong(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeFloatSize + i10;
                        t2Var = this;
                    }
                    t2Var = this;
                    iComputeDoubleSize = i10;
                    break;
                case 17:
                    if (t2Var.t(abstractMessageLite, i4, i6, i5, i)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeGroupSize(i7, (MessageLite) unsafe.getObject(abstractMessageLite, j), t2Var.q(i4));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 18:
                    iComputeLazyFieldSize = d3.c(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 19:
                    iComputeLazyFieldSize = d3.b(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 20:
                    List list = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls2 = d3.a;
                    if (list.size() == 0) {
                        iComputeTagSize = 0;
                    } else {
                        iComputeTagSize = (CodedOutputStream.computeTagSize(i7) * list.size()) + d3.e(list);
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 21:
                    List list2 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls3 = d3.a;
                    size = list2.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.i(list2);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 22:
                    List list3 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls4 = d3.a;
                    size = list3.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.d(list3);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 23:
                    iComputeLazyFieldSize = d3.c(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 24:
                    iComputeLazyFieldSize = d3.b(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 25:
                    List list4 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls5 = d3.a;
                    int size3 = list4.size();
                    iComputeDoubleSize = i10 + (size3 == 0 ? 0 : CodedOutputStream.computeBoolSize(i7, true) * size3);
                    break;
                case 26:
                    List list5 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls6 = d3.a;
                    int size4 = list5.size();
                    if (size4 == 0) {
                        iComputeTagSize = 0;
                    } else {
                        iComputeTagSize = CodedOutputStream.computeTagSize(i7) * size4;
                        if (list5 instanceof LazyStringList) {
                            LazyStringList lazyStringList = (LazyStringList) list5;
                            for (int i11 = 0; i11 < size4; i11++) {
                                Object raw = lazyStringList.getRaw(i11);
                                iComputeTagSize = (raw instanceof ByteString ? CodedOutputStream.computeBytesSizeNoTag((ByteString) raw) : CodedOutputStream.computeStringSizeNoTag((String) raw)) + iComputeTagSize;
                            }
                        } else {
                            for (int i12 = 0; i12 < size4; i12++) {
                                Object obj = list5.get(i12);
                                iComputeTagSize = (obj instanceof ByteString ? CodedOutputStream.computeBytesSizeNoTag((ByteString) obj) : CodedOutputStream.computeStringSizeNoTag((String) obj)) + iComputeTagSize;
                            }
                        }
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 27:
                    List list6 = (List) unsafe.getObject(abstractMessageLite, j);
                    br1 br1VarQ2 = t2Var.q(i4);
                    Class cls7 = d3.a;
                    int size5 = list6.size();
                    if (size5 == 0) {
                        iComputeTagSize3 = 0;
                    } else {
                        iComputeTagSize3 = CodedOutputStream.computeTagSize(i7) * size5;
                        for (int i13 = 0; i13 < size5; i13++) {
                            Object obj2 = list6.get(i13);
                            iComputeTagSize3 = (obj2 instanceof LazyFieldLite ? CodedOutputStream.computeLazyFieldSizeNoTag((LazyFieldLite) obj2) : CodedOutputStream.computeMessageSizeNoTag((MessageLite) obj2, br1VarQ2)) + iComputeTagSize3;
                        }
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize3;
                    break;
                case 28:
                    List list7 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls8 = d3.a;
                    int size6 = list7.size();
                    if (size6 == 0) {
                        iComputeTagSize = 0;
                    } else {
                        iComputeTagSize = CodedOutputStream.computeTagSize(i7) * size6;
                        for (int i14 = 0; i14 < list7.size(); i14++) {
                            iComputeTagSize += CodedOutputStream.computeBytesSizeNoTag((ByteString) list7.get(i14));
                        }
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 29:
                    List list8 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls9 = d3.a;
                    size = list8.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.h(list8);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 30:
                    List list9 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls10 = d3.a;
                    size = list9.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.a(list9);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 31:
                    iComputeLazyFieldSize = d3.b(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 32:
                    iComputeLazyFieldSize = d3.c(i7, (List) unsafe.getObject(abstractMessageLite, j));
                    iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    break;
                case 33:
                    List list10 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls11 = d3.a;
                    size = list10.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.f(list10);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 34:
                    List list11 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls12 = d3.a;
                    size = list11.size();
                    if (size == 0) {
                        iComputeTagSize = 0;
                    } else {
                        i2 = d3.g(list11);
                        iComputeTagSize2 = CodedOutputStream.computeTagSize(i7);
                        iComputeTagSize = (iComputeTagSize2 * size) + i2;
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 35:
                    List list12 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls13 = d3.a;
                    size2 = list12.size() * 8;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 36:
                    List list13 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls14 = d3.a;
                    size2 = list13.size() * 4;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 37:
                    size2 = d3.e((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 38:
                    size2 = d3.i((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 39:
                    size2 = d3.d((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 40:
                    List list14 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls15 = d3.a;
                    size2 = list14.size() * 8;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 41:
                    List list15 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls16 = d3.a;
                    size2 = list15.size() * 4;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 42:
                    List list16 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls17 = d3.a;
                    size2 = list16.size();
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 43:
                    size2 = d3.h((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 44:
                    size2 = d3.a((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 45:
                    List list17 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls18 = d3.a;
                    size2 = list17.size() * 4;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 46:
                    List list18 = (List) unsafe.getObject(abstractMessageLite, j);
                    Class cls19 = d3.a;
                    size2 = list18.size() * 8;
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 47:
                    size2 = d3.f((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 48:
                    size2 = d3.g((List) unsafe.getObject(abstractMessageLite, j));
                    if (size2 > 0) {
                        iComputeTagSize4 = CodedOutputStream.computeTagSize(i7);
                        iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(size2);
                        iComputeDoubleSize = iComputeUInt32SizeNoTag + iComputeTagSize4 + size2 + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 49:
                    List list19 = (List) unsafe.getObject(abstractMessageLite, j);
                    br1 br1VarQ3 = t2Var.q(i4);
                    Class cls20 = d3.a;
                    int size7 = list19.size();
                    if (size7 == 0) {
                        iComputeGroupSize = 0;
                    } else {
                        iComputeGroupSize = 0;
                        for (int i15 = 0; i15 < size7; i15++) {
                            iComputeGroupSize += CodedOutputStream.computeGroupSize(i7, (MessageLite) list19.get(i15), br1VarQ3);
                        }
                    }
                    iComputeDoubleSize = i10 + iComputeGroupSize;
                    break;
                case 50:
                    Object object3 = unsafe.getObject(abstractMessageLite, j);
                    Object objP = t2Var.p(i4);
                    t2Var.o.getClass();
                    MapFieldLite mapFieldLite = (MapFieldLite) object3;
                    MapEntryLite mapEntryLite = (MapEntryLite) objP;
                    if (mapFieldLite.isEmpty()) {
                        iComputeTagSize = 0;
                    } else {
                        iComputeTagSize = 0;
                        for (Map.Entry entry : mapFieldLite.entrySet()) {
                            iComputeTagSize += mapEntryLite.computeMessageSize(i7, entry.getKey(), entry.getValue());
                        }
                    }
                    iComputeDoubleSize = i10 + iComputeTagSize;
                    break;
                case 51:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeDoubleSize(i7, 0.0d);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 52:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeFloatSize(i7, qf.HUE_RED);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 53:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeInt64Size(i7, E(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 54:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeUInt64Size(i7, E(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 55:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeInt32Size(i7, D(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 56:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeFixed64Size(i7, 0L);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 57:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeFixed32Size(i7, 0);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 58:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeBoolSize(i7, true);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 59:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        Object object4 = unsafe.getObject(abstractMessageLite, j);
                        iComputeDoubleSize = (object4 instanceof ByteString ? CodedOutputStream.computeBytesSize(i7, (ByteString) object4) : CodedOutputStream.computeStringSize(i7, (String) object4)) + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 60:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        Object object5 = unsafe.getObject(abstractMessageLite, j);
                        br1 br1VarQ4 = t2Var.q(i4);
                        Class cls21 = d3.a;
                        iComputeLazyFieldSize = object5 instanceof LazyFieldLite ? CodedOutputStream.computeLazyFieldSize(i7, (LazyFieldLite) object5) : CodedOutputStream.computeMessageSize(i7, (MessageLite) object5, br1VarQ4);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 61:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeBytesSize(i7, (ByteString) unsafe.getObject(abstractMessageLite, j));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 62:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeUInt32Size(i7, D(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 63:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeEnumSize(i7, D(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 64:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeSFixed32Size(i7, 0);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 65:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeSFixed64Size(i7, 0L);
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 66:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeSInt32Size(i7, D(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 67:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeSInt64Size(i7, E(j, abstractMessageLite));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                case 68:
                    if (t2Var.v(i7, i4, abstractMessageLite)) {
                        iComputeLazyFieldSize = CodedOutputStream.computeGroupSize(i7, (MessageLite) unsafe.getObject(abstractMessageLite, j), t2Var.q(i4));
                        iComputeDoubleSize = iComputeLazyFieldSize + i10;
                    } else {
                        iComputeDoubleSize = i10;
                    }
                    break;
                default:
                    iComputeDoubleSize = i10;
                    break;
            }
            i4 += 3;
            i3 = 1048575;
        }
    }

    /*  JADX ERROR: Type inference failed
        jadx.core.utils.exceptions.JadxOverflowException: Type inference error: updates count limit reached with updateSeq = 24521. Try increasing type updates limit count.
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:79)
        */
    @Override // defpackage.br1
    public final void h(java.lang.Object r20, com.google.crypto.tink.shaded.protobuf.r r21, com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite r22) {
        /*
            Method dump skipped, instruction units count: 2452
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: com.google.crypto.tink.shaded.protobuf.t2.h(java.lang.Object, com.google.crypto.tink.shaded.protobuf.r, com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite):void");
    }

    @Override // defpackage.br1
    public final void i(Object obj, byte[] bArr, int i, int i2, ab abVar) throws InvalidProtocolBufferException {
        F(obj, bArr, i, i2, 0, abVar);
    }

    @Override // defpackage.br1
    public final Object j() {
        this.k.getClass();
        return ((GeneratedMessageLite) this.e).i();
    }

    public final boolean k(GeneratedMessageLite generatedMessageLite, GeneratedMessageLite generatedMessageLite2, int i) {
        return s(i, generatedMessageLite) == s(i, generatedMessageLite2);
    }

    public final Object n(Object obj, int i, Object obj2, q3 q3Var, Object obj3) {
        Internal.EnumVerifier enumVerifierO;
        int i2 = this.a[i];
        Object objL = p92.l(R(i) & 1048575, obj);
        if (objL == null || (enumVerifierO = o(i)) == null) {
            return obj2;
        }
        this.o.getClass();
        q2 q2Var = ((MapEntryLite) p(i)).a;
        Iterator it = ((MapFieldLite) objL).entrySet().iterator();
        while (it.hasNext()) {
            Map.Entry entry = (Map.Entry) it.next();
            if (!enumVerifierO.a(((Integer) entry.getValue()).intValue())) {
                if (obj2 == null) {
                    obj2 = q3Var.a(obj3);
                }
                byte[] bArr = new byte[MapEntryLite.a(q2Var, entry.getKey(), entry.getValue())];
                CodedOutputStream codedOutputStreamNewInstance = CodedOutputStream.newInstance(bArr);
                try {
                    MapEntryLite.c(codedOutputStreamNewInstance, q2Var, entry.getKey(), entry.getValue());
                    codedOutputStreamNewInstance.checkNoSpaceLeft();
                    ki kiVar = new ki(bArr);
                    ((r3) q3Var).getClass();
                    ((UnknownFieldSetLite) obj2).f((i2 << 3) | 2, kiVar);
                    it.remove();
                } catch (IOException e) {
                    my1.m(e);
                    return null;
                }
            }
        }
        return obj2;
    }

    public final Internal.EnumVerifier o(int i) {
        return (Internal.EnumVerifier) this.b[((i / 3) * 2) + 1];
    }

    public final Object p(int i) {
        return this.b[(i / 3) * 2];
    }

    public final br1 q(int i) {
        int i2 = (i / 3) * 2;
        Object[] objArr = this.b;
        br1 br1Var = (br1) objArr[i2];
        if (br1Var != null) {
            return br1Var;
        }
        br1 br1VarA = ee1.c.a((Class) objArr[i2 + 1]);
        objArr[i2] = br1VarA;
        return br1VarA;
    }

    /* JADX WARN: Code duplicated, block: B:69:0x00f0 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:70:0x00f1 A[RETURN] */
    public final boolean s(int i, Object obj) {
        int i2 = this.a[i + 2];
        long j = i2 & 1048575;
        if (j != 1048575) {
            if (((1 << (i2 >>> 20)) & p92.j(j, obj)) != 0) {
                return true;
            }
            return false;
        }
        int iR = R(i);
        long j2 = iR & 1048575;
        switch (Q(iR)) {
            case 0:
                if (Double.doubleToRawLongBits(p92.c.g(j2, obj)) != 0) {
                    return true;
                }
                return false;
            case 1:
                if (Float.floatToRawIntBits(p92.c.h(j2, obj)) != 0) {
                    return true;
                }
                return false;
            case 2:
                if (p92.k(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 3:
                if (p92.k(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 4:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 5:
                if (p92.k(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 6:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 7:
                return p92.c.d(j2, obj);
            case 8:
                Object objL = p92.l(j2, obj);
                if (objL instanceof String) {
                    return !((String) objL).isEmpty();
                }
                if (objL instanceof ByteString) {
                    return !ByteString.EMPTY.equals(objL);
                }
                p5.g();
                return false;
            case 9:
                if (p92.l(j2, obj) != null) {
                    return true;
                }
                return false;
            case 10:
                return !ByteString.EMPTY.equals(p92.l(j2, obj));
            case 11:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 12:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 13:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 14:
                if (p92.k(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 15:
                if (p92.j(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 16:
                if (p92.k(j2, obj) != 0) {
                    return true;
                }
                return false;
            case 17:
                if (p92.l(j2, obj) != null) {
                    return true;
                }
                return false;
            default:
                p5.g();
                return false;
        }
    }

    public final boolean t(Object obj, int i, int i2, int i3, int i4) {
        if (i2 == 1048575) {
            return s(i, obj);
        }
        return (i3 & i4) != 0;
    }

    public final boolean v(int i, int i2, Object obj) {
        return p92.j((long) (this.a[i2 + 2] & 1048575), obj) == i;
    }

    public final void w(Object obj, int i, Object obj2, ExtensionRegistryLite extensionRegistryLite, r rVar) throws InvalidProtocolBufferException.InvalidWireTypeException {
        long jR = R(i) & 1048575;
        Object objL = p92.l(jR, obj);
        ov0 ov0Var = this.o;
        if (objL == null) {
            ov0Var.getClass();
            objL = MapFieldLite.emptyMapField().mutableCopy();
            p92.t(jR, obj, objL);
        } else {
            ov0Var.getClass();
            if (!((MapFieldLite) objL).isMutable()) {
                Object objMutableCopy = MapFieldLite.emptyMapField().mutableCopy();
                ov0.a(objMutableCopy, objL);
                p92.t(jR, obj, objMutableCopy);
                objL = objMutableCopy;
            }
        }
        ov0Var.getClass();
        MapFieldLite mapFieldLite = (MapFieldLite) objL;
        q2 q2Var = ((MapEntryLite) obj2).a;
        rVar.x(2);
        CodedInputStream codedInputStream = rVar.a;
        int iPushLimit = codedInputStream.pushLimit(codedInputStream.readUInt32());
        Object objI = q2Var.defaultKey;
        Object objI2 = q2Var.defaultValue;
        while (true) {
            try {
                int iA = rVar.a();
                if (iA == Integer.MAX_VALUE || codedInputStream.isAtEnd()) {
                    break;
                }
                if (iA == 1) {
                    objI = rVar.i(q2Var.keyType, null, null);
                } else if (iA != 2) {
                    try {
                        if (!rVar.y()) {
                            throw new InvalidProtocolBufferException("Unable to parse map entry.");
                        }
                    } catch (InvalidProtocolBufferException.InvalidWireTypeException unused) {
                        if (!rVar.y()) {
                            throw new InvalidProtocolBufferException("Unable to parse map entry.");
                        }
                    }
                } else {
                    objI2 = rVar.i(q2Var.valueType, q2Var.defaultValue.getClass(), extensionRegistryLite);
                }
            } catch (Throwable th) {
                codedInputStream.popLimit(iPushLimit);
                throw th;
            }
        }
        mapFieldLite.put(objI, objI2);
        codedInputStream.popLimit(iPushLimit);
    }

    public final void x(int i, Object obj, Object obj2) {
        if (s(i, obj2)) {
            long jR = R(i) & 1048575;
            Unsafe unsafe = q;
            Object object = unsafe.getObject(obj2, jR);
            if (object == null) {
                throw new IllegalStateException("Source subfield " + this.a[i] + " is present but null: " + obj2);
            }
            br1 br1VarQ = q(i);
            if (!s(i, obj)) {
                if (u(object)) {
                    Object objJ = br1VarQ.j();
                    br1VarQ.a(objJ, object);
                    unsafe.putObject(obj, jR, objJ);
                } else {
                    unsafe.putObject(obj, jR, object);
                }
                L(i, obj);
                return;
            }
            Object object2 = unsafe.getObject(obj, jR);
            if (!u(object2)) {
                Object objJ2 = br1VarQ.j();
                br1VarQ.a(objJ2, object2);
                unsafe.putObject(obj, jR, objJ2);
                object2 = objJ2;
            }
            br1VarQ.a(object2, object);
        }
    }

    public final void y(int i, Object obj, Object obj2) {
        int[] iArr = this.a;
        int i2 = iArr[i];
        if (v(i2, i, obj2)) {
            long jR = R(i) & 1048575;
            Unsafe unsafe = q;
            Object object = unsafe.getObject(obj2, jR);
            if (object == null) {
                throw new IllegalStateException("Source subfield " + iArr[i] + " is present but null: " + obj2);
            }
            br1 br1VarQ = q(i);
            if (!v(i2, i, obj)) {
                if (u(object)) {
                    Object objJ = br1VarQ.j();
                    br1VarQ.a(objJ, object);
                    unsafe.putObject(obj, jR, objJ);
                } else {
                    unsafe.putObject(obj, jR, object);
                }
                M(i2, i, obj);
                return;
            }
            Object object2 = unsafe.getObject(obj, jR);
            if (!u(object2)) {
                Object objJ2 = br1VarQ.j();
                br1VarQ.a(objJ2, object2);
                unsafe.putObject(obj, jR, objJ2);
                object2 = objJ2;
            }
            br1VarQ.a(object2, object);
        }
    }

    public final Object z(int i, Object obj) {
        br1 br1VarQ = q(i);
        long jR = R(i) & 1048575;
        if (!s(i, obj)) {
            return br1VarQ.j();
        }
        Object object = q.getObject(obj, jR);
        if (u(object)) {
            return object;
        }
        Object objJ = br1VarQ.j();
        if (object != null) {
            br1VarQ.a(objJ, object);
        }
        return objJ;
    }
}
