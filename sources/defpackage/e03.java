package defpackage;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.animation.TypeEvaluator;
import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.os.Parcel;
import android.os.Parcelable;
import android.text.TextUtils;
import android.util.Property;
import android.view.View;
import android.view.ViewAnimationUtils;
import android.view.ViewGroup;
import android.view.ViewParent;
import androidx.core.view.ViewCompat;
import androidx.profileinstaller.ProfileVersion;
import com.google.android.material.shape.CornerTreatment;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.FileInputStream;
import java.io.IOException;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.BitSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e03 {
    public static final byte[] a = {112, 114, 111, 0};
    public static final byte[] b = {112, 114, 109, 0};

    public static boolean A(ByteArrayOutputStream byteArrayOutputStream, byte[] bArr, py[] pyVarArr) throws IOException {
        ArrayList arrayList;
        int length;
        byte[] bArr2 = ProfileVersion.a;
        int i = 0;
        if (!Arrays.equals(bArr, bArr2)) {
            byte[] bArr3 = ProfileVersion.b;
            if (Arrays.equals(bArr, bArr3)) {
                byte[] bArrK = k(pyVarArr, bArr3);
                px2.t(byteArrayOutputStream, pyVarArr.length, 1);
                px2.t(byteArrayOutputStream, bArrK.length, 4);
                byte[] bArrG = px2.g(bArrK);
                px2.t(byteArrayOutputStream, bArrG.length, 4);
                byteArrayOutputStream.write(bArrG);
                return true;
            }
            byte[] bArr4 = ProfileVersion.d;
            if (Arrays.equals(bArr, bArr4)) {
                px2.t(byteArrayOutputStream, pyVarArr.length, 1);
                for (py pyVar : pyVarArr) {
                    int size = pyVar.i.size() * 4;
                    String strN = n(pyVar.a, pyVar.b, bArr4);
                    Charset charset = StandardCharsets.UTF_8;
                    px2.u(byteArrayOutputStream, strN.getBytes(charset).length);
                    px2.u(byteArrayOutputStream, pyVar.h.length);
                    px2.t(byteArrayOutputStream, size, 4);
                    px2.t(byteArrayOutputStream, pyVar.c, 4);
                    byteArrayOutputStream.write(strN.getBytes(charset));
                    Iterator it = pyVar.i.keySet().iterator();
                    while (it.hasNext()) {
                        px2.u(byteArrayOutputStream, ((Integer) it.next()).intValue());
                        px2.u(byteArrayOutputStream, 0);
                    }
                    for (int i2 : pyVar.h) {
                        px2.u(byteArrayOutputStream, i2);
                    }
                }
                return true;
            }
            byte[] bArr5 = ProfileVersion.c;
            if (Arrays.equals(bArr, bArr5)) {
                byte[] bArrK2 = k(pyVarArr, bArr5);
                px2.t(byteArrayOutputStream, pyVarArr.length, 1);
                px2.t(byteArrayOutputStream, bArrK2.length, 4);
                byte[] bArrG2 = px2.g(bArrK2);
                px2.t(byteArrayOutputStream, bArrG2.length, 4);
                byteArrayOutputStream.write(bArrG2);
                return true;
            }
            byte[] bArr6 = ProfileVersion.e;
            if (!Arrays.equals(bArr, bArr6)) {
                return false;
            }
            px2.u(byteArrayOutputStream, pyVarArr.length);
            for (py pyVar2 : pyVarArr) {
                String str = pyVar2.a;
                TreeMap treeMap = pyVar2.i;
                String strN2 = n(str, pyVar2.b, bArr6);
                Charset charset2 = StandardCharsets.UTF_8;
                px2.u(byteArrayOutputStream, strN2.getBytes(charset2).length);
                px2.u(byteArrayOutputStream, treeMap.size());
                px2.u(byteArrayOutputStream, pyVar2.h.length);
                px2.t(byteArrayOutputStream, pyVar2.c, 4);
                byteArrayOutputStream.write(strN2.getBytes(charset2));
                Iterator it2 = treeMap.keySet().iterator();
                while (it2.hasNext()) {
                    px2.u(byteArrayOutputStream, ((Integer) it2.next()).intValue());
                }
                for (int i3 : pyVar2.h) {
                    px2.u(byteArrayOutputStream, i3);
                }
            }
            return true;
        }
        ArrayList arrayList2 = new ArrayList(3);
        ArrayList arrayList3 = new ArrayList(3);
        ByteArrayOutputStream byteArrayOutputStream2 = new ByteArrayOutputStream();
        try {
            px2.u(byteArrayOutputStream2, pyVarArr.length);
            int i4 = 2;
            int i5 = 2;
            for (py pyVar3 : pyVarArr) {
                px2.t(byteArrayOutputStream2, pyVar3.c, 4);
                px2.t(byteArrayOutputStream2, pyVar3.d, 4);
                px2.t(byteArrayOutputStream2, pyVar3.g, 4);
                String strN3 = n(pyVar3.a, pyVar3.b, bArr2);
                Charset charset3 = StandardCharsets.UTF_8;
                int length2 = strN3.getBytes(charset3).length;
                px2.u(byteArrayOutputStream2, length2);
                i5 = i5 + 14 + length2;
                byteArrayOutputStream2.write(strN3.getBytes(charset3));
            }
            byte[] byteArray = byteArrayOutputStream2.toByteArray();
            if (i5 != byteArray.length) {
                throw new IllegalStateException("Expected size " + i5 + ", does not match actual size " + byteArray.length);
            }
            ii2 ii2Var = new ii2(i90.DEX_FILES, byteArray, false);
            byteArrayOutputStream2.close();
            arrayList2.add(ii2Var);
            ByteArrayOutputStream byteArrayOutputStream3 = new ByteArrayOutputStream();
            int i6 = 0;
            for (int i7 = 0; i7 < pyVarArr.length; i7++) {
                try {
                    py pyVar4 = pyVarArr[i7];
                    px2.u(byteArrayOutputStream3, i7);
                    px2.u(byteArrayOutputStream3, pyVar4.e);
                    i6 = i6 + 4 + (pyVar4.e * i4);
                    int[] iArr = pyVar4.h;
                    int length3 = iArr.length;
                    int i8 = 0;
                    int i9 = 0;
                    while (i8 < length3) {
                        int i10 = iArr[i8];
                        px2.u(byteArrayOutputStream3, i10 - i9);
                        i8++;
                        i4 = i4;
                        i9 = i10;
                    }
                } catch (Throwable th) {
                    try {
                        byteArrayOutputStream3.close();
                        throw th;
                    } catch (Throwable th2) {
                        th.addSuppressed(th2);
                        throw th;
                    }
                }
            }
            byte[] byteArray2 = byteArrayOutputStream3.toByteArray();
            if (i6 != byteArray2.length) {
                throw new IllegalStateException("Expected size " + i6 + ", does not match actual size " + byteArray2.length);
            }
            ii2 ii2Var2 = new ii2(i90.CLASSES, byteArray2, true);
            byteArrayOutputStream3.close();
            arrayList2.add(ii2Var2);
            ByteArrayOutputStream byteArrayOutputStream4 = new ByteArrayOutputStream();
            int i11 = 0;
            int i12 = 0;
            while (i11 < pyVarArr.length) {
                try {
                    py pyVar5 = pyVarArr[i11];
                    Iterator it3 = pyVar5.i.entrySet().iterator();
                    int iIntValue = i;
                    while (it3.hasNext()) {
                        iIntValue |= ((Integer) ((Map.Entry) it3.next()).getValue()).intValue();
                    }
                    ByteArrayOutputStream byteArrayOutputStream5 = new ByteArrayOutputStream();
                    try {
                        D(byteArrayOutputStream5, iIntValue, pyVar5);
                        byte[] byteArray3 = byteArrayOutputStream5.toByteArray();
                        byteArrayOutputStream5.close();
                        ByteArrayOutputStream byteArrayOutputStream6 = new ByteArrayOutputStream();
                        try {
                            E(byteArrayOutputStream6, pyVar5);
                            byte[] byteArray4 = byteArrayOutputStream6.toByteArray();
                            byteArrayOutputStream6.close();
                            px2.u(byteArrayOutputStream4, i11);
                            int length4 = byteArray3.length + 2 + byteArray4.length;
                            int i13 = i12 + 6;
                            ArrayList arrayList4 = arrayList3;
                            px2.t(byteArrayOutputStream4, length4, 4);
                            px2.u(byteArrayOutputStream4, iIntValue);
                            byteArrayOutputStream4.write(byteArray3);
                            byteArrayOutputStream4.write(byteArray4);
                            i12 = i13 + length4;
                            i11++;
                            arrayList3 = arrayList4;
                            i = 0;
                        } catch (Throwable th3) {
                            try {
                                byteArrayOutputStream6.close();
                                throw th3;
                            } catch (Throwable th4) {
                                th3.addSuppressed(th4);
                                throw th3;
                            }
                        }
                    } catch (Throwable th5) {
                        try {
                            byteArrayOutputStream5.close();
                            throw th5;
                        } catch (Throwable th6) {
                            th5.addSuppressed(th6);
                            throw th5;
                        }
                    }
                } catch (Throwable th7) {
                    try {
                        byteArrayOutputStream4.close();
                        throw th7;
                    } catch (Throwable th8) {
                        th7.addSuppressed(th8);
                        throw th7;
                    }
                }
            }
            ArrayList arrayList5 = arrayList3;
            byte[] byteArray5 = byteArrayOutputStream4.toByteArray();
            if (i12 != byteArray5.length) {
                throw new IllegalStateException("Expected size " + i12 + ", does not match actual size " + byteArray5.length);
            }
            ii2 ii2Var3 = new ii2(i90.METHODS, byteArray5, true);
            byteArrayOutputStream4.close();
            arrayList2.add(ii2Var3);
            long size2 = 12 + ((long) (arrayList2.size() * 16));
            px2.t(byteArrayOutputStream, arrayList2.size(), 4);
            int i14 = 0;
            while (i14 < arrayList2.size()) {
                ii2 ii2Var4 = (ii2) arrayList2.get(i14);
                i90 i90Var = ii2Var4.a;
                byte[] bArr7 = ii2Var4.b;
                px2.t(byteArrayOutputStream, i90Var.a, 4);
                px2.t(byteArrayOutputStream, size2, 4);
                if (ii2Var4.c) {
                    long length5 = bArr7.length;
                    byte[] bArrG3 = px2.g(bArr7);
                    arrayList = arrayList5;
                    arrayList.add(bArrG3);
                    px2.t(byteArrayOutputStream, bArrG3.length, 4);
                    px2.t(byteArrayOutputStream, length5, 4);
                    length = bArrG3.length;
                } else {
                    arrayList = arrayList5;
                    arrayList.add(bArr7);
                    px2.t(byteArrayOutputStream, bArr7.length, 4);
                    px2.t(byteArrayOutputStream, 0L, 4);
                    length = bArr7.length;
                }
                size2 += (long) length;
                i14++;
                arrayList5 = arrayList;
            }
            ArrayList arrayList6 = arrayList5;
            for (int i15 = 0; i15 < arrayList6.size(); i15++) {
                byteArrayOutputStream.write((byte[]) arrayList6.get(i15));
            }
            return true;
        } catch (Throwable th9) {
            try {
                byteArrayOutputStream2.close();
                throw th9;
            } catch (Throwable th10) {
                th9.addSuppressed(th10);
                throw th9;
            }
        }
    }

    public static void B(ByteArrayOutputStream byteArrayOutputStream, py pyVar) throws IOException {
        E(byteArrayOutputStream, pyVar);
        int i = pyVar.g;
        int[] iArr = pyVar.h;
        int length = iArr.length;
        int i2 = 0;
        int i3 = 0;
        while (i2 < length) {
            int i4 = iArr[i2];
            px2.u(byteArrayOutputStream, i4 - i3);
            i2++;
            i3 = i4;
        }
        byte[] bArr = new byte[(((i * 2) + 7) & (-8)) / 8];
        for (Map.Entry entry : pyVar.i.entrySet()) {
            int iIntValue = ((Integer) entry.getKey()).intValue();
            int iIntValue2 = ((Integer) entry.getValue()).intValue();
            if ((iIntValue2 & 2) != 0) {
                int i5 = iIntValue / 8;
                bArr[i5] = (byte) (bArr[i5] | (1 << (iIntValue % 8)));
            }
            if ((iIntValue2 & 4) != 0) {
                int i6 = iIntValue + i;
                int i7 = i6 / 8;
                bArr[i7] = (byte) ((1 << (i6 % 8)) | bArr[i7]);
            }
        }
        byteArrayOutputStream.write(bArr);
    }

    public static void C(ByteArrayOutputStream byteArrayOutputStream, py pyVar, String str) throws IOException {
        Charset charset = StandardCharsets.UTF_8;
        px2.u(byteArrayOutputStream, str.getBytes(charset).length);
        px2.u(byteArrayOutputStream, pyVar.e);
        px2.t(byteArrayOutputStream, pyVar.f, 4);
        px2.t(byteArrayOutputStream, pyVar.c, 4);
        px2.t(byteArrayOutputStream, pyVar.g, 4);
        byteArrayOutputStream.write(str.getBytes(charset));
    }

    public static void D(ByteArrayOutputStream byteArrayOutputStream, int i, py pyVar) throws IOException {
        int i2 = pyVar.g;
        byte[] bArr = new byte[(((Integer.bitCount(i & (-2)) * i2) + 7) & (-8)) / 8];
        for (Map.Entry entry : pyVar.i.entrySet()) {
            int iIntValue = ((Integer) entry.getKey()).intValue();
            int iIntValue2 = ((Integer) entry.getValue()).intValue();
            int i3 = 0;
            for (int i4 = 1; i4 <= 4; i4 <<= 1) {
                if (i4 != 1 && (i4 & i) != 0) {
                    if ((i4 & iIntValue2) == i4) {
                        int i5 = (i3 * i2) + iIntValue;
                        int i6 = i5 / 8;
                        bArr[i6] = (byte) ((1 << (i5 % 8)) | bArr[i6]);
                    }
                    i3++;
                }
            }
        }
        byteArrayOutputStream.write(bArr);
    }

    public static void E(ByteArrayOutputStream byteArrayOutputStream, py pyVar) throws IOException {
        int i = 0;
        for (Map.Entry entry : pyVar.i.entrySet()) {
            int iIntValue = ((Integer) entry.getKey()).intValue();
            if ((((Integer) entry.getValue()).intValue() & 1) != 0) {
                px2.u(byteArrayOutputStream, iIntValue - i);
                px2.u(byteArrayOutputStream, 0);
                i = iIntValue;
            }
        }
    }

    public static void F(Parcel parcel, List list) {
        if (list == null) {
            parcel.writeInt(-1);
            return;
        }
        int size = list.size();
        parcel.writeInt(size);
        for (int i = 0; i < size; i++) {
            G(parcel, (Parcelable) list.get(i));
        }
    }

    public static void G(Parcel parcel, Parcelable parcelable) {
        if (parcelable == null) {
            parcel.writeInt(0);
        } else {
            parcel.writeInt(1);
            parcelable.writeToParcel(parcel, 0);
        }
    }

    public static Parcelable H(Bundle bundle, String str) {
        ClassLoader classLoader = e03.class.getClassLoader();
        g(classLoader);
        bundle.setClassLoader(classLoader);
        Bundle bundle2 = bundle.getBundle("map_state");
        if (bundle2 == null) {
            return null;
        }
        bundle2.setClassLoader(classLoader);
        return bundle2.getParcelable(str);
    }

    public static String I(String str, String str2) {
        StringBuilder sb = new StringBuilder(str.length() + 1 + String.valueOf(str2).length());
        sb.append(str);
        sb.append(":");
        sb.append(str2);
        return sb.toString();
    }

    public static /* synthetic */ boolean J(AtomicReferenceFieldUpdater atomicReferenceFieldUpdater, p13 p13Var, Object obj, Object obj2) {
        while (!atomicReferenceFieldUpdater.compareAndSet(p13Var, obj, obj2)) {
            if (atomicReferenceFieldUpdater.get(p13Var) != obj && atomicReferenceFieldUpdater.get(p13Var) != obj) {
                return false;
            }
        }
        return true;
    }

    public static /* synthetic */ boolean K(AtomicReferenceFieldUpdater atomicReferenceFieldUpdater, pi3 pi3Var, Object obj, Object obj2) {
        while (!atomicReferenceFieldUpdater.compareAndSet(pi3Var, obj, obj2)) {
            if (atomicReferenceFieldUpdater.get(pi3Var) != obj && atomicReferenceFieldUpdater.get(pi3Var) != obj) {
                return false;
            }
        }
        return true;
    }

    public static String L(String str, String str2, String str3) {
        int length = String.valueOf(str2).length();
        StringBuilder sb = new StringBuilder(str.length() + 2 + length + String.valueOf(str3).length());
        sb.append(str);
        sb.append(":");
        sb.append(str2);
        sb.append(":");
        sb.append(str3);
        return sb.toString();
    }

    public static void M(Bundle bundle, Bundle bundle2) {
        if (bundle == null || bundle2 == null) {
            return;
        }
        Parcelable parcelableH = H(bundle, "MapOptions");
        if (parcelableH != null) {
            N(bundle2, "MapOptions", parcelableH);
        }
        Parcelable parcelableH2 = H(bundle, "StreetViewPanoramaOptions");
        if (parcelableH2 != null) {
            N(bundle2, "StreetViewPanoramaOptions", parcelableH2);
        }
        Parcelable parcelableH3 = H(bundle, "camera");
        if (parcelableH3 != null) {
            N(bundle2, "camera", parcelableH3);
        }
        if (bundle.containsKey("position")) {
            bundle2.putString("position", bundle.getString("position"));
        }
        if (bundle.containsKey("com.google.android.wearable.compat.extra.LOWBIT_AMBIENT")) {
            bundle2.putBoolean("com.google.android.wearable.compat.extra.LOWBIT_AMBIENT", bundle.getBoolean("com.google.android.wearable.compat.extra.LOWBIT_AMBIENT", false));
        }
    }

    public static void N(Bundle bundle, String str, Parcelable parcelable) {
        ClassLoader classLoader = e03.class.getClassLoader();
        g(classLoader);
        bundle.setClassLoader(classLoader);
        Bundle bundle2 = bundle.getBundle("map_state");
        if (bundle2 == null) {
            bundle2 = new Bundle();
        }
        bundle2.setClassLoader(classLoader);
        bundle2.putParcelable(str, parcelable);
        bundle.putBundle("map_state", bundle2);
    }

    public static void a(Throwable th, Throwable th2) throws IllegalAccessException, InvocationTargetException {
        th.getClass();
        th2.getClass();
        if (th != th2) {
            ((bn0) hb1.IMPLEMENTATIONS).getClass();
            Integer num = zm0.sdkVersion;
            if (num == null || num.intValue() >= 19) {
                th.addSuppressed(th2);
                return;
            }
            Method method = fb1.addSuppressed;
            if (method != null) {
                method.invoke(th, th2);
            }
        }
    }

    public static void b(boolean z, String str) {
        if (z) {
            return;
        }
        jj1.h(str);
    }

    public static void c(boolean z, String str, Object... objArr) {
        if (!z) {
            throw new IllegalArgumentException(String.format(str, objArr));
        }
    }

    public static void d(Handler handler) {
        Looper looperMyLooper = Looper.myLooper();
        if (looperMyLooper != handler.getLooper()) {
            String name = looperMyLooper != null ? looperMyLooper.getThread().getName() : "null current looper";
            String name2 = handler.getLooper().getThread().getName();
            StringBuilder sb = new StringBuilder(String.valueOf(name).length() + String.valueOf(name2).length() + 35 + 1);
            sb.append("Must be called on ");
            sb.append(name2);
            sb.append(" thread, but got ");
            sb.append(name);
            sb.append(".");
            throw new IllegalStateException(sb.toString());
        }
    }

    public static void e(String str) {
        if (Looper.getMainLooper() == Looper.myLooper()) {
            return;
        }
        my1.k(str);
    }

    public static void f(String str) {
        if (TextUtils.isEmpty(str)) {
            jj1.h("Given String is empty or null");
        }
    }

    public static void g(Object obj) {
        if (obj != null) {
            return;
        }
        cs.h("null reference");
    }

    public static void h(Object obj, String str) {
        if (obj != null) {
            return;
        }
        cs.h(str);
    }

    public static void i(String str, boolean z) {
        if (z) {
            return;
        }
        my1.k(str);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static AnimatorSet j(in inVar, float f, float f2, float f3) {
        ObjectAnimator objectAnimatorOfObject = ObjectAnimator.ofObject(inVar, (Property<in, V>) fn.CIRCULAR_REVEAL, (TypeEvaluator) en.CIRCULAR_REVEAL, (Object[]) new hn[]{new hn(f, f2, f3)});
        hn revealInfo = inVar.getRevealInfo();
        if (revealInfo == null) {
            my1.k("Caller must set a non-null RevealInfo before calling this.");
            return null;
        }
        Animator animatorCreateCircularReveal = ViewAnimationUtils.createCircularReveal((View) inVar, (int) f, (int) f2, revealInfo.radius, f3);
        AnimatorSet animatorSet = new AnimatorSet();
        animatorSet.playTogether(objectAnimatorOfObject, animatorCreateCircularReveal);
        return animatorSet;
    }

    public static byte[] k(py[] pyVarArr, byte[] bArr) throws IOException {
        int i = 0;
        int length = 0;
        for (py pyVar : pyVarArr) {
            length += ((((pyVar.g * 2) + 7) & (-8)) / 8) + (pyVar.e * 2) + n(pyVar.a, pyVar.b, bArr).getBytes(StandardCharsets.UTF_8).length + 16 + pyVar.f;
        }
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream(length);
        if (Arrays.equals(bArr, ProfileVersion.c)) {
            int length2 = pyVarArr.length;
            while (i < length2) {
                py pyVar2 = pyVarArr[i];
                C(byteArrayOutputStream, pyVar2, n(pyVar2.a, pyVar2.b, bArr));
                B(byteArrayOutputStream, pyVar2);
                i++;
            }
        } else {
            for (py pyVar3 : pyVarArr) {
                C(byteArrayOutputStream, pyVar3, n(pyVar3.a, pyVar3.b, bArr));
            }
            int length3 = pyVarArr.length;
            while (i < length3) {
                B(byteArrayOutputStream, pyVarArr[i]);
                i++;
            }
        }
        if (byteArrayOutputStream.size() == length) {
            return byteArrayOutputStream.toByteArray();
        }
        throw new IllegalStateException("The bytes saved do not match expectation. actual=" + byteArrayOutputStream.size() + " expected=" + length);
    }

    public static CornerTreatment l(int i) {
        if (i != 0) {
            return i != 1 ? new ym1() : new dv();
        }
        return new ym1();
    }

    public static String m(ByteString byteString) {
        StringBuilder sb = new StringBuilder(byteString.size());
        for (int i = 0; i < byteString.size(); i++) {
            byte bByteAt = byteString.byteAt(i);
            if (bByteAt == 34) {
                sb.append("\\\"");
            } else if (bByteAt == 39) {
                sb.append("\\'");
            } else if (bByteAt != 92) {
                switch (bByteAt) {
                    case 7:
                        sb.append("\\a");
                        break;
                    case 8:
                        sb.append("\\b");
                        break;
                    case 9:
                        sb.append("\\t");
                        break;
                    case 10:
                        sb.append("\\n");
                        break;
                    case 11:
                        sb.append("\\v");
                        break;
                    case 12:
                        sb.append("\\f");
                        break;
                    case 13:
                        sb.append("\\r");
                        break;
                    default:
                        if (bByteAt < 32 || bByteAt > 126) {
                            sb.append('\\');
                            sb.append((char) (((bByteAt >>> 6) & 3) + 48));
                            sb.append((char) (((bByteAt >>> 3) & 7) + 48));
                            sb.append((char) ((bByteAt & 7) + 48));
                        } else {
                            sb.append((char) bByteAt);
                        }
                        break;
                }
            } else {
                sb.append("\\\\");
            }
        }
        return sb.toString();
    }

    public static String n(String str, String str2, byte[] bArr) {
        byte[] bArr2 = ProfileVersion.e;
        boolean zEquals = Arrays.equals(bArr, bArr2);
        byte[] bArr3 = ProfileVersion.d;
        Object obj = (zEquals || Arrays.equals(bArr, bArr3)) ? ":" : "!";
        if (str.length() <= 0) {
            if ("!".equals(obj)) {
                return str2.replace(":", "!");
            }
            if (":".equals(obj)) {
                return str2.replace("!", ":");
            }
        } else {
            if (str2.equals("classes.dex")) {
                return str;
            }
            if (str2.contains("!") || str2.contains(":")) {
                if ("!".equals(obj)) {
                    return str2.replace(":", "!");
                }
                if (":".equals(obj)) {
                    return str2.replace("!", ":");
                }
            } else if (!str2.endsWith(".apk")) {
                return b2.s(new StringBuilder(str), (Arrays.equals(bArr, bArr2) || Arrays.equals(bArr, bArr3)) ? ":" : "!", str2);
            }
        }
        return str2;
    }

    public static final void o(String str, Bundle bundle, List list) {
        list.getClass();
        bundle.putStringArrayList(str, list instanceof ArrayList ? (ArrayList) list : new ArrayList<>(list));
    }

    public static int[] p(ByteArrayInputStream byteArrayInputStream, int i) {
        int[] iArr = new int[i];
        int iR = 0;
        for (int i2 = 0; i2 < i; i2++) {
            iR += (int) px2.r(byteArrayInputStream, 2);
            iArr[i2] = iR;
        }
        return iArr;
    }

    public static py[] q(FileInputStream fileInputStream, byte[] bArr, byte[] bArr2, py[] pyVarArr) throws IOException {
        byte[] bArr3 = ProfileVersion.f;
        if (!Arrays.equals(bArr, bArr3)) {
            if (!Arrays.equals(bArr, ProfileVersion.g)) {
                my1.k("Unsupported meta version");
                return null;
            }
            int iR = (int) px2.r(fileInputStream, 2);
            byte[] bArrP = px2.p(fileInputStream, (int) px2.r(fileInputStream, 4), (int) px2.r(fileInputStream, 4));
            if (fileInputStream.read() > 0) {
                my1.k("Content found after the end of file");
                return null;
            }
            ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream(bArrP);
            try {
                py[] pyVarArrS = s(byteArrayInputStream, bArr2, iR, pyVarArr);
                byteArrayInputStream.close();
                return pyVarArrS;
            } catch (Throwable th) {
                try {
                    byteArrayInputStream.close();
                } catch (Throwable th2) {
                    th.addSuppressed(th2);
                }
                throw th;
            }
        }
        if (Arrays.equals(ProfileVersion.a, bArr2)) {
            my1.k("Requires new Baseline Profile Metadata. Please rebuild the APK with Android Gradle Plugin 7.2 Canary 7 or higher");
            return null;
        }
        if (!Arrays.equals(bArr, bArr3)) {
            my1.k("Unsupported meta version");
            return null;
        }
        int iR2 = (int) px2.r(fileInputStream, 1);
        byte[] bArrP2 = px2.p(fileInputStream, (int) px2.r(fileInputStream, 4), (int) px2.r(fileInputStream, 4));
        if (fileInputStream.read() > 0) {
            my1.k("Content found after the end of file");
            return null;
        }
        ByteArrayInputStream byteArrayInputStream2 = new ByteArrayInputStream(bArrP2);
        try {
            py[] pyVarArrR = r(byteArrayInputStream2, iR2, pyVarArr);
            byteArrayInputStream2.close();
            return pyVarArrR;
        } catch (Throwable th3) {
            try {
                byteArrayInputStream2.close();
            } catch (Throwable th4) {
                th3.addSuppressed(th4);
            }
            throw th3;
        }
    }

    public static py[] r(ByteArrayInputStream byteArrayInputStream, int i, py[] pyVarArr) {
        if (byteArrayInputStream.available() == 0) {
            return new py[0];
        }
        if (i != pyVarArr.length) {
            my1.k("Mismatched number of dex files found in metadata");
            return null;
        }
        String[] strArr = new String[i];
        int[] iArr = new int[i];
        for (int i2 = 0; i2 < i; i2++) {
            int iR = (int) px2.r(byteArrayInputStream, 2);
            iArr[i2] = (int) px2.r(byteArrayInputStream, 2);
            strArr[i2] = new String(px2.o(byteArrayInputStream, iR), StandardCharsets.UTF_8);
        }
        for (int i3 = 0; i3 < i; i3++) {
            py pyVar = pyVarArr[i3];
            if (!pyVar.b.equals(strArr[i3])) {
                my1.k("Order of dexfiles in metadata did not match baseline");
                return null;
            }
            int i4 = iArr[i3];
            pyVar.e = i4;
            pyVar.h = p(byteArrayInputStream, i4);
        }
        return pyVarArr;
    }

    public static py[] s(ByteArrayInputStream byteArrayInputStream, byte[] bArr, int i, py[] pyVarArr) throws IOException {
        py pyVar;
        if (byteArrayInputStream.available() == 0) {
            return new py[0];
        }
        if (i != pyVarArr.length) {
            my1.k("Mismatched number of dex files found in metadata");
            return null;
        }
        for (int i2 = 0; i2 < i; i2++) {
            px2.r(byteArrayInputStream, 2);
            String str = new String(px2.o(byteArrayInputStream, (int) px2.r(byteArrayInputStream, 2)), StandardCharsets.UTF_8);
            long jR = px2.r(byteArrayInputStream, 4);
            int iR = (int) px2.r(byteArrayInputStream, 2);
            if (pyVarArr.length <= 0) {
                pyVar = null;
                break;
            }
            int iIndexOf = str.indexOf("!");
            if (iIndexOf < 0) {
                iIndexOf = str.indexOf(":");
            }
            String strSubstring = iIndexOf > 0 ? str.substring(iIndexOf + 1) : str;
            int i3 = 0;
            while (true) {
                if (i3 >= pyVarArr.length) {
                    pyVar = null;
                    break;
                }
                if (pyVarArr[i3].b.equals(strSubstring)) {
                    pyVar = pyVarArr[i3];
                    break;
                }
                i3++;
            }
            if (pyVar == null) {
                my1.k("Missing profile key: ".concat(str));
                return null;
            }
            pyVar.d = jR;
            int[] iArrP = p(byteArrayInputStream, iR);
            if (Arrays.equals(bArr, ProfileVersion.e)) {
                pyVar.e = iR;
                pyVar.h = iArrP;
            }
        }
        return pyVarArr;
    }

    public static py[] t(FileInputStream fileInputStream, byte[] bArr, String str) throws IOException {
        if (!Arrays.equals(bArr, ProfileVersion.b)) {
            my1.k("Unsupported version");
            return null;
        }
        int iR = (int) px2.r(fileInputStream, 1);
        byte[] bArrP = px2.p(fileInputStream, (int) px2.r(fileInputStream, 4), (int) px2.r(fileInputStream, 4));
        if (fileInputStream.read() > 0) {
            my1.k("Content found after the end of file");
            return null;
        }
        ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream(bArrP);
        try {
            py[] pyVarArrV = v(byteArrayInputStream, str, iR);
            byteArrayInputStream.close();
            return pyVarArrV;
        } catch (Throwable th) {
            try {
                byteArrayInputStream.close();
            } catch (Throwable th2) {
                th.addSuppressed(th2);
            }
            throw th;
        }
    }

    public static Object u(Parcel parcel, Parcelable.Creator creator) {
        if (parcel.readInt() != 0) {
            return creator.createFromParcel(parcel);
        }
        return null;
    }

    public static py[] v(ByteArrayInputStream byteArrayInputStream, String str, int i) throws IOException {
        int i2 = 0;
        if (byteArrayInputStream.available() == 0) {
            return new py[0];
        }
        py[] pyVarArr = new py[i];
        for (int i3 = 0; i3 < i; i3++) {
            int iR = (int) px2.r(byteArrayInputStream, 2);
            int iR2 = (int) px2.r(byteArrayInputStream, 2);
            pyVarArr[i3] = new py(str, new String(px2.o(byteArrayInputStream, iR), StandardCharsets.UTF_8), px2.r(byteArrayInputStream, 4), iR2, (int) px2.r(byteArrayInputStream, 4), (int) px2.r(byteArrayInputStream, 4), new int[iR2], new TreeMap());
        }
        int i4 = 0;
        while (i4 < i) {
            py pyVar = pyVarArr[i4];
            int iAvailable = byteArrayInputStream.available();
            int i5 = pyVar.f;
            int i6 = pyVar.g;
            TreeMap treeMap = pyVar.i;
            int i7 = iAvailable - i5;
            int iR3 = i2;
            while (byteArrayInputStream.available() > i7) {
                iR3 += (int) px2.r(byteArrayInputStream, 2);
                treeMap.put(Integer.valueOf(iR3), 1);
                int iR4 = (int) px2.r(byteArrayInputStream, 2);
                while (iR4 > 0) {
                    px2.r(byteArrayInputStream, 2);
                    int iR5 = (int) px2.r(byteArrayInputStream, 1);
                    if (iR5 != 6 && iR5 != 7) {
                        while (iR5 > 0) {
                            px2.r(byteArrayInputStream, 1);
                            int i8 = i2;
                            int i9 = i4;
                            for (int iR6 = (int) px2.r(byteArrayInputStream, 1); iR6 > 0; iR6--) {
                                px2.r(byteArrayInputStream, 2);
                            }
                            iR5--;
                            i2 = i8;
                            i4 = i9;
                        }
                    }
                    iR4--;
                    i2 = i2;
                    i4 = i4;
                }
            }
            int i10 = i2;
            int i11 = i4;
            if (byteArrayInputStream.available() != i7) {
                my1.k("Read too much data during profile line parse");
                return null;
            }
            pyVar.h = p(byteArrayInputStream, pyVar.e);
            BitSet bitSetValueOf = BitSet.valueOf(px2.o(byteArrayInputStream, (((i6 * 2) + 7) & (-8)) / 8));
            for (int i12 = i10; i12 < i6; i12++) {
                int i13 = bitSetValueOf.get(i12) ? 2 : i10;
                if (bitSetValueOf.get(i12 + i6)) {
                    i13 |= 4;
                }
                if (i13 != 0) {
                    Integer numValueOf = (Integer) treeMap.get(Integer.valueOf(i12));
                    if (numValueOf == null) {
                        numValueOf = Integer.valueOf(i10);
                    }
                    treeMap.put(Integer.valueOf(i12), Integer.valueOf(i13 | numValueOf.intValue()));
                }
            }
            i4 = i11 + 1;
            i2 = i10;
        }
        return pyVarArr;
    }

    public static void w(ViewGroup viewGroup, float f) {
        Drawable background = viewGroup.getBackground();
        if (background instanceof MaterialShapeDrawable) {
            ((MaterialShapeDrawable) background).setElevation(f);
        }
    }

    public static void x(View view, MaterialShapeDrawable materialShapeDrawable) {
        if (materialShapeDrawable.isElevationOverlayEnabled()) {
            float elevation = qf.HUE_RED;
            for (ViewParent parent = view.getParent(); parent instanceof View; parent = parent.getParent()) {
                elevation += ViewCompat.getElevation((View) parent);
            }
            materialShapeDrawable.setParentAbsoluteElevation(elevation);
        }
    }

    public static void y(ViewGroup viewGroup) {
        Drawable background = viewGroup.getBackground();
        if (background instanceof MaterialShapeDrawable) {
            x(viewGroup, (MaterialShapeDrawable) background);
        }
    }

    public static final void z(String str, ln lnVar) {
        String str2;
        String str3 = "in the polymorphic scope of '" + lnVar.getSimpleName() + '\'';
        if (str == null) {
            str2 = "Class discriminator was missing and no default serializers were registered " + str3 + '.';
        } else {
            str2 = "Serializer for subclass '" + str + "' is not found " + str3 + ".\nCheck if class with serial name '" + str + "' exists and serializer is registered in a corresponding SerializersModule.\nTo be registered automatically, class '" + str + "' has to be '@Serializable', and the base class '" + lnVar.getSimpleName() + "' has to be sealed and '@Serializable'.";
        }
        throw new ql0(str2);
    }
}
