package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.graphics.Typeface;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;
import android.util.SparseArray;
import android.util.TypedValue;
import java.io.IOException;
import java.util.WeakHashMap;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class nl1 {
    public static final int ID_NULL = 0;
    public static final ThreadLocal a = new ThreadLocal();
    public static final WeakHashMap b = new WeakHashMap(0);
    public static final Object c = new Object();

    public static void a(kl1 kl1Var, int i, ColorStateList colorStateList, Resources.Theme theme) {
        synchronized (c) {
            try {
                WeakHashMap weakHashMap = b;
                SparseArray sparseArray = (SparseArray) weakHashMap.get(kl1Var);
                if (sparseArray == null) {
                    sparseArray = new SparseArray();
                    weakHashMap.put(kl1Var, sparseArray);
                }
                sparseArray.append(i, new jl1(colorStateList, kl1Var.a.getConfiguration(), theme));
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static Typeface b(Context context, int i) {
        if (context.isRestricted()) {
            return null;
        }
        return c(context, i, new TypedValue(), 0, null, false, false);
    }

    /* JADX WARN: Code duplicated, block: B:39:0x00c8  */
    public static Typeface c(Context context, int i, TypedValue typedValue, int i2, ml1 ml1Var, boolean z, boolean z2) {
        Resources resources = context.getResources();
        resources.getValue(i, typedValue, true);
        CharSequence charSequence = typedValue.string;
        if (charSequence == null) {
            throw new Resources.NotFoundException("Resource \"" + resources.getResourceName(i) + "\" (" + Integer.toHexString(i) + ") is not a Font: " + typedValue);
        }
        String string = charSequence.toString();
        Typeface typefaceA = null;
        if (string.startsWith("res/")) {
            int i3 = typedValue.assetCookie;
            vu0 vu0Var = g72.b;
            Typeface typeface = (Typeface) vu0Var.c(g72.b(resources, i, string, i3, i2));
            byte b2 = 17;
            if (typeface != null) {
                if (ml1Var != null) {
                    new Handler(Looper.getMainLooper()).post(new e8(ml1Var, typeface, b2));
                }
                typefaceA = typeface;
            } else if (!z2) {
                try {
                    if (string.toLowerCase().endsWith(".xml")) {
                        vb0 vb0VarA = zb0.a(resources.getXml(i), resources);
                        if (vb0VarA == null) {
                            Log.e("ResourcesCompat", "Failed to find font-family tag");
                            if (ml1Var != null) {
                                ml1Var.a(-3);
                            }
                        } else {
                            typefaceA = g72.a(context, vb0VarA, resources, i, string, typedValue.assetCookie, i2, ml1Var, z);
                        }
                    } else {
                        int i4 = typedValue.assetCookie;
                        Typeface typefaceD = g72.a.d(context, resources, i, string, i2);
                        if (typefaceD != null) {
                            vu0Var.d(g72.b(resources, i, string, i4, i2), typefaceD);
                        }
                        if (ml1Var != null) {
                            if (typefaceD != null) {
                                new Handler(Looper.getMainLooper()).post(new e8(ml1Var, typefaceD, b2));
                            } else {
                                ml1Var.a(-3);
                            }
                        }
                        typefaceA = typefaceD;
                    }
                } catch (IOException e) {
                    Log.e("ResourcesCompat", "Failed to read xml resource ".concat(string), e);
                    if (ml1Var != null) {
                        ml1Var.a(-3);
                    }
                } catch (XmlPullParserException e2) {
                    Log.e("ResourcesCompat", "Failed to parse xml resource ".concat(string), e2);
                    if (ml1Var != null) {
                        ml1Var.a(-3);
                    }
                }
            }
        } else if (ml1Var != null) {
            ml1Var.a(-3);
        }
        if (typefaceA != null || ml1Var != null || z2) {
            return typefaceA;
        }
        throw new Resources.NotFoundException("Font resource ID #0x" + Integer.toHexString(i) + " could not be retrieved.");
    }
}
