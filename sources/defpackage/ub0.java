package defpackage;

import android.content.Context;
import android.content.pm.PackageManager;
import android.graphics.Typeface;
import android.os.Build;
import androidx.tracing.Trace;
import java.util.List;
import java.util.concurrent.LinkedBlockingDeque;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ub0 {
    public static final vu0 a = new vu0(16);
    public static final ThreadPoolExecutor b;
    public static final Object c;
    public static final qv1 d;

    static {
        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(0, 1, 10000L, TimeUnit.MILLISECONDS, new LinkedBlockingDeque(), new g2((byte) 2));
        threadPoolExecutor.allowCoreThreadTimeOut(true);
        b = threadPoolExecutor;
        c = new Object();
        d = new qv1(0);
    }

    public static String a(int i, List list) {
        StringBuilder sb = new StringBuilder();
        for (int i2 = 0; i2 < list.size(); i2++) {
            sb.append(((ob0) list.get(i2)).g);
            sb.append("-");
            sb.append(i);
            if (i2 < list.size() - 1) {
                sb.append(";");
            }
        }
        return sb.toString();
    }

    public static tb0 b(String str, Context context, List list, int i) {
        int i2;
        Typeface typefaceB;
        vu0 vu0Var = a;
        Trace.beginSection("getFontSync");
        try {
            Typeface typeface = (Typeface) vu0Var.c(str);
            if (typeface != null) {
                tb0 tb0Var = new tb0(typeface);
                Trace.endSection();
                return tb0Var;
            }
            try {
                ac0 ac0VarA = nb0.a(context, list);
                List list2 = ac0VarA.b;
                boolean z = ac0VarA.a;
                if (!z) {
                    bc0[] bc0VarArr = (bc0[]) list2.get(0);
                    if (bc0VarArr == null || bc0VarArr.length == 0) {
                        i2 = 1;
                    } else {
                        int length = bc0VarArr.length;
                        int i3 = 0;
                        while (true) {
                            if (i3 >= length) {
                                i2 = 0;
                                break;
                            }
                            int i4 = bc0VarArr[i3].f;
                            if (i4 != 0) {
                                if (i4 >= 0) {
                                    i2 = i4;
                                    break;
                                }
                                i2 = -3;
                                break;
                            }
                            i3++;
                        }
                    }
                } else {
                    if (!z) {
                        i2 = -3;
                        break;
                    }
                    i2 = -2;
                }
                if (i2 != 0) {
                    tb0 tb0Var2 = new tb0(i2);
                    Trace.endSection();
                    return tb0Var2;
                }
                if (list2.size() <= 1 || Build.VERSION.SDK_INT < 29) {
                    bc0[] bc0VarArr2 = (bc0[]) list2.get(0);
                    boolean z2 = g72.DOWNLOADABLE_FALLBACK_DEBUG;
                    Trace.beginSection("TypefaceCompat.createFromFontInfo");
                    try {
                        typefaceB = g72.a.b(context, bc0VarArr2, i);
                        Trace.endSection();
                    } catch (Throwable th) {
                        Trace.endSection();
                        throw th;
                    }
                } else {
                    boolean z3 = g72.DOWNLOADABLE_FALLBACK_DEBUG;
                    Trace.beginSection("TypefaceCompat.createFromFontInfoWithFallback");
                    try {
                        typefaceB = g72.a.c(context, list2, i);
                        Trace.endSection();
                    } catch (Throwable th2) {
                        Trace.endSection();
                        throw th2;
                    }
                }
                if (typefaceB == null) {
                    tb0 tb0Var3 = new tb0(-3);
                    Trace.endSection();
                    return tb0Var3;
                }
                vu0Var.d(str, typefaceB);
                tb0 tb0Var4 = new tb0(typefaceB);
                Trace.endSection();
                return tb0Var4;
            } catch (PackageManager.NameNotFoundException unused) {
                tb0 tb0Var5 = new tb0(-1);
                Trace.endSection();
                return tb0Var5;
            }
        } catch (Throwable th3) {
            Trace.endSection();
            throw th3;
        }
    }
}
