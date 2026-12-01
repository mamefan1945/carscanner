package defpackage;

import android.content.Context;
import android.content.res.Resources;
import android.graphics.Paint;
import android.graphics.Typeface;
import android.graphics.fonts.Font;
import android.graphics.fonts.FontFamily;
import android.graphics.text.PositionedGlyphs;
import android.graphics.text.TextRunShaper;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.text.TextUtils;
import android.util.Log;
import androidx.tracing.Trace;
import java.io.IOException;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Objects;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class g72 {
    public static final boolean DOWNLOADABLE_FALLBACK_DEBUG = false;
    public static final boolean DOWNLOADABLE_FONT_TRACING = true;
    public static final n72 a;
    public static final vu0 b;
    public static Paint c;

    /* JADX WARN: Code duplicated, block: B:21:0x0050  */
    static {
        Trace.beginSection("TypefaceCompat static init");
        int i = Build.VERSION.SDK_INT;
        if (i >= 31) {
            a = new m72();
        } else if (i >= 29) {
            a = new l72();
        } else if (i >= 28) {
            a = new k72();
        } else if (i >= 26) {
            a = new j72();
        } else if (i < 24) {
            a = new h72();
        } else {
            Method method = i72.c;
            if (method == null) {
                Log.w("TypefaceCompatApi24Impl", "Unable to collect necessary private methods.Fallback to legacy implementation.");
            }
            if (method != null) {
                a = new i72();
            } else {
                a = new h72();
            }
        }
        b = new vu0(16);
        c = null;
        Trace.endSection();
    }

    public static Typeface a(Context context, vb0 vb0Var, Resources resources, int i, String str, int i2, int i3, ml1 ml1Var, boolean z) {
        Typeface typefaceA;
        Typeface typefaceBuild;
        FontFamily fontFamilyBuild;
        byte b2 = 17;
        int i4 = -3;
        if (vb0Var instanceof yb0) {
            yb0 yb0Var = (yb0) vb0Var;
            String str2 = yb0Var.d;
            typefaceA = null;
            byte b3 = 1;
            byte b4 = 0;
            if (TextUtils.isEmpty(str2) || (typefaceBuild = c(str2)) == null) {
                ArrayList arrayList = yb0Var.a;
                if (arrayList.size() != 1) {
                    if (Build.VERSION.SDK_INT >= 31) {
                        int i5 = 0;
                        while (true) {
                            if (i5 >= arrayList.size()) {
                                Typeface.CustomFallbackBuilder customFallbackBuilder = null;
                                int i6 = 0;
                                while (true) {
                                    if (i6 < arrayList.size()) {
                                        ob0 ob0Var = (ob0) arrayList.get(i6);
                                        if (i6 == arrayList.size() - 1 && TextUtils.isEmpty(ob0Var.f)) {
                                            customFallbackBuilder.setSystemFallback(ob0Var.e);
                                        } else {
                                            String str3 = ob0Var.e;
                                            String str4 = ob0Var.f;
                                            Font fontD = d(c(str3));
                                            if (fontD == null) {
                                                Log.w("TypefaceCompat", "Unable identify the primary font for " + ob0Var.e + ". Falling back to provider font.");
                                            } else {
                                                if (TextUtils.isEmpty(str4)) {
                                                    fontFamilyBuild = new FontFamily.Builder(fontD).build();
                                                } else {
                                                    try {
                                                        fontFamilyBuild = new FontFamily.Builder(xm1.f(fontD).setFontVariationSettings(str4).build()).build();
                                                    } catch (IOException unused) {
                                                        Log.e("TypefaceCompat", "Failed to clone Font instance. Fall back to provider font.");
                                                    }
                                                }
                                                if (customFallbackBuilder == null) {
                                                    customFallbackBuilder = new Typeface.CustomFallbackBuilder(fontFamilyBuild);
                                                } else {
                                                    customFallbackBuilder.addCustomFallback(fontFamilyBuild);
                                                }
                                                i6++;
                                            }
                                        }
                                    }
                                    typefaceBuild = customFallbackBuilder.build();
                                    break;
                                }
                            }
                            if (c(((ob0) arrayList.get(i5)).e) != null) {
                                i5++;
                            }
                            typefaceBuild = null;
                            break;
                        }
                    }
                    typefaceBuild = null;
                    break;
                }
                typefaceBuild = c(((ob0) arrayList.get(0)).e);
            }
            if (typefaceBuild != null) {
                if (ml1Var != null) {
                    new Handler(Looper.getMainLooper()).post(new e8(ml1Var, typefaceBuild, b2));
                }
                b.d(b(resources, i, str, i2, i3), typefaceBuild);
                return typefaceBuild;
            }
            boolean z2 = !z ? ml1Var != null : yb0Var.c != 0;
            int i7 = z ? yb0Var.b : -1;
            Handler handler = new Handler(Looper.getMainLooper());
            f72 f72Var = new f72();
            f72Var.a = ml1Var;
            ArrayList arrayList2 = yb0Var.a;
            d70 d70Var = new d70(handler, (byte) 1);
            g9 g9Var = new g9((Object) f72Var, (Object) d70Var, (byte) 3);
            byte b5 = 5;
            if (!z2) {
                String strA = ub0.a(i3, arrayList2);
                Typeface typeface = (Typeface) ub0.a.c(strA);
                if (typeface != null) {
                    d70Var.execute(new w23(f72Var, typeface, b5));
                    typefaceA = typeface;
                } else {
                    sb0 sb0Var = new sb0(g9Var, b4);
                    synchronized (ub0.c) {
                        try {
                            qv1 qv1Var = ub0.d;
                            ArrayList arrayList3 = (ArrayList) qv1Var.get(strA);
                            if (arrayList3 != null) {
                                arrayList3.add(sb0Var);
                            } else {
                                ArrayList arrayList4 = new ArrayList();
                                arrayList4.add(sb0Var);
                                qv1Var.put(strA, arrayList4);
                                rb0 rb0Var = new rb0(strA, context, arrayList2, i3, (byte) 1);
                                ThreadPoolExecutor threadPoolExecutor = ub0.b;
                                sb0 sb0Var2 = new sb0(strA, b3);
                                Handler handler2 = Looper.myLooper() == null ? new Handler(Looper.getMainLooper()) : new Handler();
                                ae aeVar = new ae();
                                aeVar.b = rb0Var;
                                aeVar.c = sb0Var2;
                                aeVar.d = handler2;
                                threadPoolExecutor.execute(aeVar);
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                    }
                }
            } else {
                if (arrayList2.size() > 1) {
                    jj1.h("Fallbacks with blocking fetches are not supported for performance reasons");
                    return null;
                }
                ob0 ob0Var2 = (ob0) arrayList2.get(0);
                vu0 vu0Var = ub0.a;
                ArrayList arrayList5 = new ArrayList(1);
                Object obj = new Object[]{ob0Var2}[0];
                Objects.requireNonNull(obj);
                arrayList5.add(obj);
                String strA2 = ub0.a(i3, Collections.unmodifiableList(arrayList5));
                Typeface typeface2 = (Typeface) ub0.a.c(strA2);
                if (typeface2 != null) {
                    d70Var.execute(new w23(f72Var, typeface2, b5));
                    typefaceA = typeface2;
                } else if (i7 == -1) {
                    Object[] objArr = {ob0Var2};
                    ArrayList arrayList6 = new ArrayList(1);
                    Object obj2 = objArr[0];
                    Objects.requireNonNull(obj2);
                    arrayList6.add(obj2);
                    tb0 tb0VarB = ub0.b(strA2, context, Collections.unmodifiableList(arrayList6), i3);
                    g9Var.y(tb0VarB);
                    typefaceA = tb0VarB.a;
                } else {
                    try {
                        try {
                            try {
                                tb0 tb0Var = (tb0) ub0.b.submit(new rb0(strA2, context, ob0Var2, i3, (byte) 0)).get(i7, TimeUnit.MILLISECONDS);
                                g9Var.y(tb0Var);
                                typefaceA = tb0Var.a;
                            } catch (ExecutionException e) {
                                throw new RuntimeException(e);
                            } catch (TimeoutException unused2) {
                                throw new InterruptedException("timeout");
                            }
                        } catch (InterruptedException e2) {
                            throw e2;
                        }
                    } catch (InterruptedException unused3) {
                        ((d70) g9Var.c).execute(new af((f72) g9Var.b, i4, b3));
                    }
                }
            }
        } else {
            typefaceA = a.a(context, (wb0) vb0Var, resources, i3);
            if (ml1Var != null) {
                if (typefaceA != null) {
                    new Handler(Looper.getMainLooper()).post(new e8(ml1Var, typefaceA, b2));
                } else {
                    ml1Var.a(-3);
                }
            }
        }
        if (typefaceA != null) {
            b.d(b(resources, i, str, i2, i3), typefaceA);
        }
        return typefaceA;
    }

    public static String b(Resources resources, int i, String str, int i2, int i3) {
        return resources.getResourcePackageName(i) + '-' + str + '-' + i2 + '-' + i + '-' + i3;
    }

    public static Typeface c(String str) {
        if (str != null && !str.isEmpty()) {
            Typeface typefaceCreate = Typeface.create(str, 0);
            Typeface typefaceCreate2 = Typeface.create(Typeface.DEFAULT, 0);
            if (typefaceCreate != null && !typefaceCreate.equals(typefaceCreate2)) {
                return typefaceCreate;
            }
        }
        return null;
    }

    public static Font d(Typeface typeface) {
        Paint paint = c;
        if (paint == null) {
            paint = new Paint();
            c = paint;
        }
        paint.setTextSize(10.0f);
        c.setTypeface(typeface);
        PositionedGlyphs positionedGlyphsShapeTextRun = TextRunShaper.shapeTextRun((CharSequence) " ", 0, 1, 0, 1, qf.HUE_RED, qf.HUE_RED, false, c);
        if (positionedGlyphsShapeTextRun.glyphCount() == 0) {
            return null;
        }
        return positionedGlyphsShapeTextRun.getFont(0);
    }
}
