package defpackage;

import android.R;
import android.content.Context;
import android.content.pm.PackageManager;
import android.content.res.TypedArray;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.Base64;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import kotlin.Function;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlin.jvm.internal.markers.KMappedMarker;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class d72 implements cw1 {
    public static final i02 a = new i02("REMOVED_TASK");
    public static final i02 b = new i02("CLOSED_EMPTY");
    public static final gy2 c = new gy2(3);
    public static Boolean d;
    public static Boolean e;
    public static Boolean f;
    public static Boolean g;

    public static String B(List list) throws NoSuchAlgorithmException, IOException {
        int i;
        MessageDigest messageDigest = MessageDigest.getInstance("SHA256");
        byte[] bArr = new byte[8192];
        Iterator it = list.iterator();
        while (it.hasNext()) {
            FileInputStream fileInputStream = new FileInputStream((File) it.next());
            do {
                try {
                    i = fileInputStream.read(bArr);
                    if (i > 0) {
                        messageDigest.update(bArr, 0, i);
                    }
                } catch (Throwable th) {
                    try {
                        fileInputStream.close();
                    } catch (Throwable unused) {
                    }
                    throw th;
                }
            } while (i != -1);
            fileInputStream.close();
        }
        return Base64.encodeToString(messageDigest.digest(), 11);
    }

    public static void C(String str, oe3 oe3Var) {
        if (oe3Var != null) {
            return;
        }
        cs.h(b2.q("null value in entry: ", str.toString(), "=null"));
    }

    public static Collection c(Object obj) {
        if ((obj instanceof KMappedMarker) && !(obj instanceof pp0)) {
            x(obj, "kotlin.collections.MutableCollection");
            throw null;
        }
        try {
            return (Collection) obj;
        } catch (ClassCastException e2) {
            im0.t(e2, d72.class.getName());
            throw e2;
        }
    }

    public static Map d(LinkedHashMap linkedHashMap) {
        if (!(linkedHashMap instanceof KMappedMarker)) {
            return linkedHashMap;
        }
        x(linkedHashMap, "kotlin.collections.MutableMap");
        throw null;
    }

    public static void e(int i, Object obj) {
        if (obj == null || p(i, obj)) {
            return;
        }
        x(obj, "kotlin.jvm.functions.Function" + i);
        throw null;
    }

    public static final rl1 h(Throwable th) {
        th.getClass();
        return new rl1(th);
    }

    public static boolean i(Object obj, Object obj2) {
        if (obj != obj2) {
            return obj != null && obj.equals(obj2);
        }
        return true;
    }

    public static final Class j(KClass kClass) {
        kClass.getClass();
        Class clsA = ((jn) kClass).a();
        clsA.getClass();
        return clsA;
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public static final Class k(KClass kClass) {
        Class clsA = ((jn) kClass).a();
        if (clsA.isPrimitive()) {
            String name = clsA.getName();
            switch (name.hashCode()) {
                case -1325958191:
                    if (name.equals("double")) {
                        return Double.class;
                    }
                    break;
                case 104431:
                    if (name.equals("int")) {
                        return Integer.class;
                    }
                    break;
                case 3039496:
                    if (name.equals("byte")) {
                        return Byte.class;
                    }
                    break;
                case 3052374:
                    if (name.equals("char")) {
                        return Character.class;
                    }
                    break;
                case 3327612:
                    if (name.equals("long")) {
                        return Long.class;
                    }
                    break;
                case 3625364:
                    if (name.equals("void")) {
                        return Void.class;
                    }
                    break;
                case 64711720:
                    if (name.equals(TypedValues.Custom.S_BOOLEAN)) {
                        return Boolean.class;
                    }
                    break;
                case 97526364:
                    if (name.equals(TypedValues.Custom.S_FLOAT)) {
                        return Float.class;
                    }
                    break;
                case 109413500:
                    if (name.equals("short")) {
                        return Short.class;
                    }
                    break;
            }
        }
        return clsA;
    }

    public static Object l(Class cls, Bundle bundle, String str) {
        if (Build.VERSION.SDK_INT >= 34) {
            return f1.d(cls, bundle, str);
        }
        Parcelable parcelable = bundle.getParcelable(str);
        if (cls.isInstance(parcelable)) {
            return parcelable;
        }
        return null;
    }

    public static ArrayList m(Class cls, Bundle bundle, String str) {
        return Build.VERSION.SDK_INT >= 34 ? f1.e(cls, bundle, str) : bundle.getParcelableArrayList(str);
    }

    public static boolean p(int i, Object obj) {
        int iA;
        if (obj instanceof Function) {
            if (obj instanceof nf0) {
                iA = ((nf0) obj).a();
            } else if (obj instanceof Function0) {
                iA = 0;
            } else if (obj instanceof Function1) {
                iA = 1;
            } else if (obj instanceof Function2) {
                iA = 2;
            } else if (obj instanceof hf0) {
                iA = 3;
            } else if (obj instanceof if0) {
                iA = 4;
            } else {
                iA = obj instanceof zg2 ? 6 : -1;
            }
            if (iA == i) {
                return true;
            }
        }
        return false;
    }

    public static boolean q(Context context) {
        PackageManager packageManager = context.getPackageManager();
        Boolean boolValueOf = d;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(packageManager.hasSystemFeature("android.hardware.type.watch"));
            d = boolValueOf;
        }
        if (boolValueOf.booleanValue() && Build.VERSION.SDK_INT < 24) {
            return true;
        }
        Boolean boolValueOf2 = e;
        if (boolValueOf2 == null) {
            boolValueOf2 = Boolean.valueOf(context.getPackageManager().hasSystemFeature("cn.google"));
            e = boolValueOf2;
        }
        if (boolValueOf2.booleanValue()) {
            return !uy1.e() || Build.VERSION.SDK_INT >= 30;
        }
        return false;
    }

    public static void x(Object obj, String str) {
        ClassCastException classCastException = new ClassCastException(b2.q(obj == null ? "null" : obj.getClass().getName(), " cannot be cast to ", str));
        im0.t(classCastException, d72.class.getName());
        throw classCastException;
    }

    public static final void y(Object obj) {
        if (obj instanceof rl1) {
            throw ((rl1) obj).exception;
        }
    }

    public static int z(Context context, int i) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(R.style.Animation.Activity, new int[]{i});
        int resourceId = typedArrayObtainStyledAttributes.getResourceId(0, -1);
        typedArrayObtainStyledAttributes.recycle();
        return resourceId;
    }

    public abstract boolean A(int i, View view);

    @Override // defpackage.cw1
    public float a(View view, ViewGroup viewGroup) {
        return view.getTranslationX();
    }

    public int f(int i, View view) {
        return view.getLeft();
    }

    public int g(int i, View view) {
        return view.getTop();
    }

    public int n(View view) {
        return 0;
    }

    public int o() {
        return 0;
    }

    public abstract void v(View view, int i, int i2);

    public abstract void w(View view, float f2, float f3);

    public void s(int i) {
    }

    public void u(int i) {
    }

    public void r(int i, int i2) {
    }

    public void t(int i, View view) {
    }
}
