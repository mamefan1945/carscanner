package defpackage;

import android.animation.TimeInterpolator;
import android.content.Context;
import android.graphics.drawable.Icon;
import android.net.Uri;
import android.os.Build;
import android.system.ErrnoException;
import android.system.Os;
import android.util.Log;
import android.util.TypedValue;
import android.view.animation.AnimationUtils;
import android.view.animation.PathInterpolator;
import androidx.core.graphics.drawable.IconCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.exifinterface.media.b;
import androidx.recyclerview.widget.ItemTouchHelper;
import java.io.BufferedInputStream;
import java.io.Closeable;
import java.io.DataInputStream;
import java.io.EOFException;
import java.io.FileDescriptor;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.Serializable;
import java.lang.reflect.InvocationTargetException;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b43 {
    public static l03 a;
    public static final byte[] b = new byte[0];

    public static void A(BigInteger bigInteger) throws GeneralSecurityException {
        if (bigInteger.bitLength() < 2048) {
            throw new GeneralSecurityException(String.format("RSA key must be of at least size %d bits, but got %d", 2048, Integer.valueOf(bigInteger.bitLength())));
        }
    }

    public static void B(wu2 wu2Var, InputStream inputStream, c23 c23Var, long j) throws Throwable {
        c23 c23Var2;
        DataInputStream dataInputStream;
        wu2 wu2Var2;
        int unsignedShort;
        byte[] bArr = new byte[AccessibilityNodeInfoCompat.ACTION_COPY];
        DataInputStream dataInputStream2 = new DataInputStream(new BufferedInputStream(inputStream, 4096));
        int i = dataInputStream2.readInt();
        if (i != -771763713) {
            String str = String.format("%x", Integer.valueOf(i));
            throw new ij1(str.length() != 0 ? "Unexpected magic=".concat(str) : new String("Unexpected magic="));
        }
        int i2 = dataInputStream2.read();
        if (i2 != 4) {
            StringBuilder sb = new StringBuilder(30);
            sb.append("Unexpected version=");
            sb.append(i2);
            throw new ij1(sb.toString());
        }
        long j2 = 0;
        while (true) {
            long j3 = j - j2;
            try {
                int unsignedShort2 = dataInputStream2.read();
                if (unsignedShort2 == -1) {
                    throw new IOException("Patch file overrun");
                }
                if (unsignedShort2 == 0) {
                    c23Var.flush();
                    return;
                }
                switch (unsignedShort2) {
                    case 247:
                        c23Var2 = c23Var;
                        unsignedShort2 = dataInputStream2.readUnsignedShort();
                        E(bArr, dataInputStream2, c23Var2, unsignedShort2, j3);
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case 248:
                        c23Var2 = c23Var;
                        unsignedShort2 = dataInputStream2.readInt();
                        E(bArr, dataInputStream2, c23Var2, unsignedShort2, j3);
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case 249:
                        c23Var2 = c23Var;
                        DataInputStream dataInputStream3 = dataInputStream2;
                        wu2 wu2Var3 = wu2Var;
                        long unsignedShort3 = dataInputStream3.readUnsignedShort();
                        int i3 = dataInputStream3.read();
                        if (i3 == -1) {
                            throw new IOException("Unexpected end of patch");
                        }
                        D(bArr, wu2Var3, c23Var2, unsignedShort3, i3, j3);
                        wu2Var = wu2Var3;
                        dataInputStream2 = dataInputStream3;
                        unsignedShort2 = i3;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                        break;
                    case ItemTouchHelper.Callback.DEFAULT_SWIPE_ANIMATION_DURATION /* 250 */:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        wu2Var2 = wu2Var;
                        long unsignedShort4 = dataInputStream.readUnsignedShort();
                        unsignedShort = dataInputStream.readUnsignedShort();
                        D(bArr, wu2Var2, c23Var2, unsignedShort4, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case 251:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        wu2Var2 = wu2Var;
                        long unsignedShort5 = dataInputStream.readUnsignedShort();
                        unsignedShort = dataInputStream.readInt();
                        D(bArr, wu2Var2, c23Var2, unsignedShort5, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case 252:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        wu2Var2 = wu2Var;
                        long j4 = dataInputStream.readInt();
                        unsignedShort = dataInputStream.read();
                        if (unsignedShort == -1) {
                            throw new IOException("Unexpected end of patch");
                        }
                        D(bArr, wu2Var2, c23Var2, j4, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                        break;
                    case 253:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        wu2Var2 = wu2Var;
                        long j5 = dataInputStream.readInt();
                        unsignedShort = dataInputStream.readUnsignedShort();
                        D(bArr, wu2Var2, c23Var2, j5, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case 254:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        wu2Var2 = wu2Var;
                        long j6 = dataInputStream.readInt();
                        unsignedShort = dataInputStream.readInt();
                        D(bArr, wu2Var2, c23Var2, j6, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    case p11.ACTION_MASK /* 255 */:
                        c23Var2 = c23Var;
                        dataInputStream = dataInputStream2;
                        long j7 = dataInputStream.readLong();
                        unsignedShort = dataInputStream.readInt();
                        wu2Var2 = wu2Var;
                        D(bArr, wu2Var2, c23Var2, j7, unsignedShort, j3);
                        wu2Var = wu2Var2;
                        unsignedShort2 = unsignedShort;
                        dataInputStream2 = dataInputStream;
                        j2 += (long) unsignedShort2;
                        c23Var = c23Var2;
                        break;
                    default:
                        c23Var2 = c23Var;
                        try {
                            E(bArr, dataInputStream2, c23Var2, unsignedShort2, j3);
                            dataInputStream = dataInputStream2;
                            dataInputStream2 = dataInputStream;
                            j2 += (long) unsignedShort2;
                            c23Var = c23Var2;
                        } catch (Throwable th) {
                            th = th;
                            Throwable th2 = th;
                            c23Var2.flush();
                            throw th2;
                        }
                        break;
                }
            } catch (Throwable th3) {
                th = th3;
                c23Var2 = c23Var;
            }
        }
    }

    public static String C(int i) {
        if (i == 0) {
            return "GRANULARITY_PERMISSION_LEVEL";
        }
        if (i == 1) {
            return "GRANULARITY_COARSE";
        }
        if (i == 2) {
            return "GRANULARITY_FINE";
        }
        p5.g();
        return null;
    }

    public static void D(byte[] bArr, wu2 wu2Var, c23 c23Var, long j, int i, long j2) throws IOException {
        InputStream inputStreamA;
        if (i < 0) {
            gi0.l("copyLength negative");
            return;
        }
        if (j < 0) {
            gi0.l("inputOffset negative");
            return;
        }
        long j3 = i;
        if (j3 > j2) {
            gi0.l("Output length overrun");
            return;
        }
        try {
            d23 d23Var = new d23(wu2Var, j, j3);
            synchronized (d23Var) {
                inputStreamA = d23Var.a(0L, d23Var.c - d23Var.b);
            }
            int i2 = i;
            while (i2 > 0) {
                try {
                    int iMin = Math.min(i2, AccessibilityNodeInfoCompat.ACTION_COPY);
                    int i3 = 0;
                    while (i3 < iMin) {
                        int i4 = inputStreamA.read(bArr, i3, iMin - i3);
                        if (i4 == -1) {
                            throw new IOException("truncated input stream");
                        }
                        i3 += i4;
                    }
                    c23Var.write(bArr, 0, iMin);
                    i2 -= iMin;
                } catch (Throwable th) {
                    try {
                        inputStreamA.close();
                        throw th;
                    } catch (Throwable unused) {
                        throw th;
                    }
                }
            }
            inputStreamA.close();
        } catch (EOFException e) {
            throw new IOException("patch underrun", e);
        }
    }

    public static void E(byte[] bArr, DataInputStream dataInputStream, c23 c23Var, int i, long j) throws IOException {
        if (i < 0) {
            gi0.l("copyLength negative");
            return;
        }
        if (i > j) {
            gi0.l("Output length overrun");
            return;
        }
        while (i > 0) {
            try {
                int iMin = Math.min(i, AccessibilityNodeInfoCompat.ACTION_COPY);
                dataInputStream.readFully(bArr, 0, iMin);
                c23Var.write(bArr, 0, iMin);
                i -= iMin;
            } catch (EOFException unused) {
                gi0.l("patch underrun");
                return;
            }
        }
    }

    public static ArrayList a(Object obj, ArrayList arrayList) {
        if (arrayList == null) {
            arrayList = new ArrayList();
        }
        if (!arrayList.contains(obj)) {
            arrayList.add(obj);
        }
        return arrayList;
    }

    public static void d(Object obj, Object obj2) {
        if (obj == null) {
            throw new NullPointerException("null key in entry: null=" + obj2);
        }
        if (obj2 != null) {
            return;
        }
        throw new NullPointerException("null value in entry: " + obj + "=null");
    }

    public static void e(int i, String str) {
        if (i >= 0) {
            return;
        }
        throw new IllegalArgumentException(str + " cannot be negative but was: " + i);
    }

    public static void f(FileDescriptor fileDescriptor) {
        try {
            Os.close(fileDescriptor);
        } catch (ErrnoException e) {
            Log.e("ExifInterfaceUtils", "Error closing fd.", e);
        }
    }

    public static void g(Closeable closeable) {
        if (closeable != null) {
            try {
                closeable.close();
            } catch (RuntimeException e) {
                throw e;
            } catch (Exception unused) {
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static long[] h(Serializable serializable) {
        if (!(serializable instanceof int[])) {
            if (serializable instanceof long[]) {
                return (long[]) serializable;
            }
            return null;
        }
        int[] iArr = (int[]) serializable;
        long[] jArr = new long[iArr.length];
        for (int i = 0; i < iArr.length; i++) {
            jArr[i] = iArr[i];
        }
        return jArr;
    }

    public static void i(b bVar, OutputStream outputStream, int i) throws IOException {
        byte[] bArr = new byte[8192];
        while (i > 0) {
            int iMin = Math.min(i, 8192);
            int i2 = bVar.read(bArr, 0, iMin);
            if (i2 != iMin) {
                gi0.l("Failed to copy the given amount of bytes from the inputstream to the output stream.");
                return;
            } else {
                i -= i2;
                outputStream.write(bArr, 0, i2);
            }
        }
    }

    public static void j(InputStream inputStream, OutputStream outputStream) throws IOException {
        byte[] bArr = new byte[8192];
        while (true) {
            int i = inputStream.read(bArr);
            if (i == -1) {
                return;
            } else {
                outputStream.write(bArr, 0, i);
            }
        }
    }

    public static IconCompat k(Icon icon) {
        icon.getClass();
        int iR = r(icon);
        if (iR == 2) {
            return IconCompat.createWithResource(null, q(icon), p(icon));
        }
        if (iR == 4) {
            return IconCompat.createWithContentUri(s(icon));
        }
        if (iR == 6) {
            return IconCompat.createWithAdaptiveBitmapContentUri(s(icon));
        }
        IconCompat iconCompat = new IconCompat(-1);
        iconCompat.a = icon;
        return iconCompat;
    }

    public static float n(int i, String[] strArr) {
        float f = Float.parseFloat(strArr[i]);
        if (f >= qf.HUE_RED && f <= 1.0f) {
            return f;
        }
        gi0.j("Motion easing control point value must be between 0 and 1; instead got: ", f);
        return qf.HUE_RED;
    }

    public static int p(Object obj) {
        if (Build.VERSION.SDK_INT >= 28) {
            return l2.l(obj);
        }
        try {
            return ((Integer) obj.getClass().getMethod("getResId", null).invoke(obj, null)).intValue();
        } catch (IllegalAccessException e) {
            Log.e("IconCompat", "Unable to get icon resource", e);
            return 0;
        } catch (NoSuchMethodException e2) {
            Log.e("IconCompat", "Unable to get icon resource", e2);
            return 0;
        } catch (InvocationTargetException e3) {
            Log.e("IconCompat", "Unable to get icon resource", e3);
            return 0;
        }
    }

    public static String q(Object obj) {
        if (Build.VERSION.SDK_INT >= 28) {
            return l2.m(obj);
        }
        try {
            return (String) obj.getClass().getMethod("getResPackage", null).invoke(obj, null);
        } catch (IllegalAccessException e) {
            Log.e("IconCompat", "Unable to get icon package", e);
            return null;
        } catch (NoSuchMethodException e2) {
            Log.e("IconCompat", "Unable to get icon package", e2);
            return null;
        } catch (InvocationTargetException e3) {
            Log.e("IconCompat", "Unable to get icon package", e3);
            return null;
        }
    }

    public static int r(Object obj) {
        if (Build.VERSION.SDK_INT >= 28) {
            return l2.x(obj);
        }
        try {
            return ((Integer) obj.getClass().getMethod("getType", null).invoke(obj, null)).intValue();
        } catch (IllegalAccessException e) {
            Log.e("IconCompat", "Unable to get icon type " + obj, e);
            return -1;
        } catch (NoSuchMethodException e2) {
            Log.e("IconCompat", "Unable to get icon type " + obj, e2);
            return -1;
        } catch (InvocationTargetException e3) {
            Log.e("IconCompat", "Unable to get icon type " + obj, e3);
            return -1;
        }
    }

    public static Uri s(Object obj) {
        if (Build.VERSION.SDK_INT >= 28) {
            return l2.y(obj);
        }
        try {
            return (Uri) obj.getClass().getMethod("getUri", null).invoke(obj, null);
        } catch (IllegalAccessException e) {
            Log.e("IconCompat", "Unable to get icon uri", e);
            return null;
        } catch (NoSuchMethodException e2) {
            Log.e("IconCompat", "Unable to get icon uri", e2);
            return null;
        } catch (InvocationTargetException e3) {
            Log.e("IconCompat", "Unable to get icon uri", e3);
            return null;
        }
    }

    public static boolean t(String str, String str2) {
        return str.startsWith(str2.concat("(")) && str.endsWith(")");
    }

    public static ArrayList u(Object obj, ArrayList arrayList) {
        if (arrayList != null) {
            arrayList.remove(obj);
            if (arrayList.isEmpty()) {
                return null;
            }
        }
        return arrayList;
    }

    public static TimeInterpolator v(Context context, int i, TimeInterpolator timeInterpolator) {
        TypedValue typedValue = new TypedValue();
        if (!context.getTheme().resolveAttribute(i, typedValue, true)) {
            return timeInterpolator;
        }
        if (typedValue.type != 3) {
            jj1.h("Motion easing theme attribute must be an @interpolator resource for ?attr/motionEasing*Interpolator attributes or a string for ?attr/motionEasing* attributes.");
            return null;
        }
        String strValueOf = String.valueOf(typedValue.string);
        if (!t(strValueOf, "cubic-bezier") && !t(strValueOf, "path")) {
            return AnimationUtils.loadInterpolator(context, typedValue.resourceId);
        }
        if (!t(strValueOf, "cubic-bezier")) {
            if (t(strValueOf, "path")) {
                return new PathInterpolator(sa1.d(strValueOf.substring(5, strValueOf.length() - 1)));
            }
            jj1.h("Invalid motion easing type: ".concat(strValueOf));
            return null;
        }
        String[] strArrSplit = strValueOf.substring(13, strValueOf.length() - 1).split(",");
        if (strArrSplit.length == 4) {
            return new PathInterpolator(n(0, strArrSplit), n(1, strArrSplit), n(2, strArrSplit), n(3, strArrSplit));
        }
        kq0.h(strArrSplit.length, "Motion easing theme attribute must have 4 control points if using bezier curve format; instead got: ");
        return null;
    }

    public static boolean y(byte[] bArr, byte[] bArr2) {
        if (bArr2 != null && bArr.length >= bArr2.length) {
            for (int i = 0; i < bArr2.length; i++) {
                if (bArr[i] == bArr2[i]) {
                }
            }
            return true;
        }
        return false;
    }

    public abstract Object b();

    public boolean c() {
        return false;
    }

    public abstract void l(int i);

    public abstract int o();

    public abstract void x();

    public abstract void z();

    public void w() {
    }
}
