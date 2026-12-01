package defpackage;

import android.content.Context;
import android.content.res.AssetManager;
import android.content.res.Resources;
import android.graphics.Typeface;
import android.graphics.fonts.FontVariationAxis;
import android.net.Uri;
import android.os.ParcelFileDescriptor;
import android.util.Log;
import java.io.IOException;
import java.lang.reflect.Array;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class j72 extends h72 {
    protected final Method mAbortCreation;
    protected final Method mAddFontFromAssetManager;
    protected final Method mAddFontFromBuffer;
    protected final Method mCreateFromFamiliesWithDefault;
    protected final Class<?> mFontFamily;
    protected final Constructor<?> mFontFamilyCtor;
    protected final Method mFreeze;

    public j72() throws NoSuchMethodException {
        Method methodM;
        Constructor<?> constructor;
        Method methodL;
        Method method;
        Method method2;
        Method method3;
        Class<?> cls = null;
        try {
            Class<?> cls2 = Class.forName("android.graphics.FontFamily");
            constructor = cls2.getConstructor(null);
            methodL = l(cls2);
            Class<?> cls3 = Integer.TYPE;
            method = cls2.getMethod("addFontFromBuffer", ByteBuffer.class, cls3, FontVariationAxis[].class, cls3, cls3);
            method2 = cls2.getMethod("freeze", null);
            method3 = cls2.getMethod("abortCreation", null);
            methodM = m(cls2);
            cls = cls2;
        } catch (ClassNotFoundException | NoSuchMethodException e) {
            Log.e("TypefaceCompatApi26Impl", "Unable to collect necessary methods for class ".concat(e.getClass().getName()), e);
            methodM = null;
            constructor = null;
            methodL = null;
            method = null;
            method2 = null;
            method3 = null;
        }
        this.mFontFamily = cls;
        this.mFontFamilyCtor = constructor;
        this.mAddFontFromAssetManager = methodL;
        this.mAddFontFromBuffer = method;
        this.mFreeze = method2;
        this.mAbortCreation = method3;
        this.mCreateFromFamiliesWithDefault = methodM;
    }

    public static Method l(Class cls) {
        Class<?> cls2 = Integer.TYPE;
        return cls.getMethod("addFontFromAssetManager", AssetManager.class, String.class, cls2, Boolean.TYPE, cls2, cls2, cls2, FontVariationAxis[].class);
    }

    @Override // defpackage.h72, defpackage.n72
    public final Typeface a(Context context, wb0 wb0Var, Resources resources, int i) throws IllegalAccessException, InstantiationException, InvocationTargetException {
        Object objNewInstance;
        if (!k()) {
            return super.a(context, wb0Var, resources, i);
        }
        try {
            objNewInstance = this.mFontFamilyCtor.newInstance(null);
        } catch (IllegalAccessException | InstantiationException | InvocationTargetException unused) {
            objNewInstance = null;
        }
        if (objNewInstance != null) {
            xb0[] xb0VarArr = wb0Var.a;
            int length = xb0VarArr.length;
            int i2 = 0;
            while (i2 < length) {
                xb0 xb0Var = xb0VarArr[i2];
                String str = xb0Var.a;
                int i3 = xb0Var.e;
                int i4 = xb0Var.b;
                boolean z = xb0Var.c;
                FontVariationAxis[] fontVariationAxisArrFromFontVariationSettings = FontVariationAxis.fromFontVariationSettings(xb0Var.d);
                j72 j72Var = this;
                Context context2 = context;
                if (j72Var.h(context2, objNewInstance, str, i3, i4, z ? 1 : 0, fontVariationAxisArrFromFontVariationSettings)) {
                    i2++;
                    this = j72Var;
                    context = context2;
                } else {
                    try {
                        j72Var.mAbortCreation.invoke(objNewInstance, null);
                    } catch (IllegalAccessException | InvocationTargetException unused2) {
                    }
                }
            }
            j72 j72Var2 = this;
            if (j72Var2.j(objNewInstance)) {
                return j72Var2.i(objNewInstance);
            }
        }
        return null;
    }

    @Override // defpackage.h72, defpackage.n72
    public final Typeface b(Context context, bc0[] bc0VarArr, int i) throws IllegalAccessException, InvocationTargetException {
        Object objNewInstance;
        Typeface typefaceI;
        boolean zBooleanValue;
        if (bc0VarArr.length >= 1) {
            if (k()) {
                HashMap map = new HashMap();
                for (bc0 bc0Var : bc0VarArr) {
                    if (bc0Var.f == 0) {
                        Uri uri = bc0Var.a;
                        if (!map.containsKey(uri)) {
                            map.put(uri, o72.d(context, uri));
                        }
                    }
                }
                Map mapUnmodifiableMap = Collections.unmodifiableMap(map);
                try {
                    objNewInstance = this.mFontFamilyCtor.newInstance(null);
                } catch (IllegalAccessException | InstantiationException | InvocationTargetException unused) {
                    objNewInstance = null;
                }
                if (objNewInstance != null) {
                    int length = bc0VarArr.length;
                    int i2 = 0;
                    boolean z = false;
                    while (i2 < length) {
                        bc0 bc0Var2 = bc0VarArr[i2];
                        ByteBuffer byteBuffer = (ByteBuffer) mapUnmodifiableMap.get(bc0Var2.a);
                        if (byteBuffer != null) {
                            try {
                                zBooleanValue = ((Boolean) this.mAddFontFromBuffer.invoke(objNewInstance, byteBuffer, Integer.valueOf(bc0Var2.b), null, Integer.valueOf(bc0Var2.c), Integer.valueOf(bc0Var2.d ? 1 : 0))).booleanValue();
                            } catch (IllegalAccessException | InvocationTargetException unused2) {
                                zBooleanValue = false;
                            }
                            if (zBooleanValue) {
                                z = true;
                            } else {
                                this.mAbortCreation.invoke(objNewInstance, null);
                            }
                        }
                        i2++;
                        z = z;
                    }
                    if (!z) {
                        this.mAbortCreation.invoke(objNewInstance, null);
                    } else if (j(objNewInstance) && (typefaceI = i(objNewInstance)) != null) {
                        return Typeface.create(typefaceI, i);
                    }
                }
            } else {
                bc0 bc0VarE = n72.e(bc0VarArr, i);
                try {
                    ParcelFileDescriptor parcelFileDescriptorOpenFileDescriptor = context.getContentResolver().openFileDescriptor(bc0VarE.a, "r", null);
                    if (parcelFileDescriptorOpenFileDescriptor != null) {
                        try {
                            Typeface typefaceBuild = new Typeface.Builder(parcelFileDescriptorOpenFileDescriptor.getFileDescriptor()).setWeight(bc0VarE.c).setItalic(bc0VarE.d).build();
                            parcelFileDescriptorOpenFileDescriptor.close();
                            return typefaceBuild;
                        } catch (Throwable th) {
                            try {
                                parcelFileDescriptorOpenFileDescriptor.close();
                            } catch (Throwable th2) {
                                th.addSuppressed(th2);
                            }
                            throw th;
                        }
                    }
                    if (parcelFileDescriptorOpenFileDescriptor != null) {
                        parcelFileDescriptorOpenFileDescriptor.close();
                        return null;
                    }
                } catch (IOException | IllegalAccessException | InvocationTargetException unused3) {
                }
            }
        }
        return null;
    }

    @Override // defpackage.n72
    public final Typeface d(Context context, Resources resources, int i, String str, int i2) throws IllegalAccessException, InstantiationException, InvocationTargetException {
        Object objNewInstance;
        if (!k()) {
            return super.d(context, resources, i, str, i2);
        }
        try {
            objNewInstance = this.mFontFamilyCtor.newInstance(null);
        } catch (IllegalAccessException | InstantiationException | InvocationTargetException unused) {
            objNewInstance = null;
        }
        if (objNewInstance != null) {
            if (!h(context, objNewInstance, str, 0, -1, -1, null)) {
                try {
                    this.mAbortCreation.invoke(objNewInstance, null);
                } catch (IllegalAccessException | InvocationTargetException unused2) {
                }
            } else if (j(objNewInstance)) {
                return i(objNewInstance);
            }
        }
        return null;
    }

    public final boolean h(Context context, Object obj, String str, int i, int i2, int i3, FontVariationAxis[] fontVariationAxisArr) {
        try {
            return ((Boolean) this.mAddFontFromAssetManager.invoke(obj, context.getAssets(), str, 0, Boolean.FALSE, Integer.valueOf(i), Integer.valueOf(i2), Integer.valueOf(i3), fontVariationAxisArr)).booleanValue();
        } catch (IllegalAccessException | InvocationTargetException unused) {
            return false;
        }
    }

    public Typeface i(Object obj) {
        try {
            Object objNewInstance = Array.newInstance(this.mFontFamily, 1);
            Array.set(objNewInstance, 0, obj);
            return (Typeface) this.mCreateFromFamiliesWithDefault.invoke(null, objNewInstance, -1, -1);
        } catch (IllegalAccessException | InvocationTargetException unused) {
            return null;
        }
    }

    public final boolean j(Object obj) {
        try {
            return ((Boolean) this.mFreeze.invoke(obj, null)).booleanValue();
        } catch (IllegalAccessException | InvocationTargetException unused) {
            return false;
        }
    }

    public final boolean k() {
        if (this.mAddFontFromAssetManager == null) {
            Log.w("TypefaceCompatApi26Impl", "Unable to collect necessary private methods. Fallback to legacy implementation.");
        }
        return this.mAddFontFromAssetManager != null;
    }

    public Method m(Class cls) throws NoSuchMethodException {
        Class cls2 = Integer.TYPE;
        Method declaredMethod = Typeface.class.getDeclaredMethod("createFromFamiliesWithDefault", Array.newInstance((Class<?>) cls, 1).getClass(), cls2, cls2);
        declaredMethod.setAccessible(true);
        return declaredMethod;
    }
}
