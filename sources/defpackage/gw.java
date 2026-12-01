package defpackage;

import android.R;
import android.animation.ObjectAnimator;
import android.animation.StateListAnimator;
import android.content.ContentProviderClient;
import android.content.res.TypedArray;
import android.drm.DrmManagerClient;
import android.graphics.Color;
import android.media.MediaDrm;
import android.media.MediaMetadataRetriever;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.window.BackEvent;
import androidx.core.graphics.ColorUtils;
import androidx.navigationevent.NavigationEvent;
import androidx.sqlite.SQLiteStatement;
import com.google.android.material.appbar.AppBarLayout;
import java.lang.reflect.Constructor;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.concurrent.ExecutorService;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class gw {
    public static final float[][] a = {new float[]{0.401288f, 0.650173f, -0.051461f}, new float[]{-0.250268f, 1.204414f, 0.045854f}, new float[]{-0.002079f, 0.048952f, 0.953127f}};
    public static final float[][] b = {new float[]{1.8620678f, -1.0112547f, 0.14918678f}, new float[]{0.38752654f, 0.62144744f, -0.00897398f}, new float[]{-0.0158415f, -0.03412294f, 1.0499644f}};
    public static final float[] c = {95.047f, 100.0f, 108.883f};
    public static final float[][] d = {new float[]{0.41233894f, 0.35762063f, 0.18051042f}, new float[]{0.2126f, 0.7152f, 0.0722f}, new float[]{0.01932141f, 0.11916382f, 0.9503448f}};
    public static final int[] e = {R.attr.stateListAnimator};

    public static gt1 a(gt1 gt1Var) {
        kv0 kv0Var = gt1Var.a;
        kv0Var.b();
        return kv0Var.i > 0 ? gt1Var : gt1.b;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static final void b(SQLiteStatement sQLiteStatement, Throwable th) throws Exception {
        if (sQLiteStatement != 0) {
            if (th != null) {
                try {
                    b2.w(sQLiteStatement);
                    return;
                } catch (Throwable th2) {
                    e03.a(th, th2);
                    return;
                }
            }
            if (sQLiteStatement instanceof AutoCloseable) {
                sQLiteStatement.close();
                return;
            }
            if (sQLiteStatement instanceof ExecutorService) {
                mp0.z((ExecutorService) sQLiteStatement);
                return;
            }
            if (sQLiteStatement instanceof TypedArray) {
                ((TypedArray) sQLiteStatement).recycle();
                return;
            }
            if (sQLiteStatement instanceof MediaMetadataRetriever) {
                ((MediaMetadataRetriever) sQLiteStatement).release();
                return;
            }
            if (sQLiteStatement instanceof MediaDrm) {
                ((MediaDrm) sQLiteStatement).release();
                return;
            }
            if (sQLiteStatement instanceof DrmManagerClient) {
                ((DrmManagerClient) sQLiteStatement).release();
            } else if (sQLiteStatement instanceof ContentProviderClient) {
                ((ContentProviderClient) sQLiteStatement).release();
            } else {
                p5.g();
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0061  */
    /* JADX WARN: Code duplicated, block: B:27:0x0062  */
    /* JADX WARN: Code duplicated, block: B:30:0x006e A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:32:0x0074 A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:34:0x007a A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:37:0x008b A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:39:0x0093 A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:42:0x009d A[Catch: all -> 0x0035, TryCatch #0 {all -> 0x0035, blocks: (B:13:0x002f, B:24:0x0051, B:28:0x0066, B:30:0x006e, B:32:0x0074, B:34:0x007a, B:37:0x008b, B:39:0x0093, B:40:0x009a, B:41:0x009c, B:42:0x009d, B:43:0x00a4, B:20:0x0046, B:23:0x004d), top: B:58:0x0021 }] */
    /* JADX WARN: Code duplicated, block: B:44:0x00a5 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:45:0x00a7  */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Code restructure failed: missing block: B:35:0x0088, code lost:
    
        if (r2.emit(r11, r0) == r1) goto L36;
     */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:35:0x0088 -> B:14:0x0032). Please report as a decompilation issue!!! */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public static final java.lang.Object c(kotlinx.coroutines.flow.FlowCollector r8, defpackage.el r9, boolean r10, defpackage.ss r11) {
        /*
            boolean r0 = r11 instanceof defpackage.ja0
            if (r0 == 0) goto L13
            r0 = r11
            ja0 r0 = (defpackage.ja0) r0
            int r1 = r0.i
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.i = r1
            goto L18
        L13:
            ja0 r0 = new ja0
            r0.<init>(r11)
        L18:
            java.lang.Object r11 = r0.h
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.i
            r3 = 2
            r4 = 1
            r5 = 0
            if (r2 == 0) goto L4a
            if (r2 == r4) goto L3e
            if (r2 != r3) goto L38
            boolean r10 = r0.g
            eh r8 = r0.f
            el r9 = r0.e
            kotlinx.coroutines.flow.FlowCollector r2 = r0.d
            defpackage.d72.y(r11)     // Catch: java.lang.Throwable -> L35
        L32:
            r11 = r8
            r8 = r2
            goto L51
        L35:
            r8 = move-exception
            goto Lad
        L38:
            java.lang.String r8 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r8)
            return r5
        L3e:
            boolean r10 = r0.g
            eh r8 = r0.f
            el r9 = r0.e
            kotlinx.coroutines.flow.FlowCollector r2 = r0.d
            defpackage.d72.y(r11)     // Catch: java.lang.Throwable -> L35
            goto L66
        L4a:
            defpackage.d72.y(r11)
            eh r11 = r9.iterator()     // Catch: java.lang.Throwable -> L35
        L51:
            r0.d = r8     // Catch: java.lang.Throwable -> L35
            r0.e = r9     // Catch: java.lang.Throwable -> L35
            r0.f = r11     // Catch: java.lang.Throwable -> L35
            r0.g = r10     // Catch: java.lang.Throwable -> L35
            r0.i = r4     // Catch: java.lang.Throwable -> L35
            java.lang.Object r2 = r11.b(r0)     // Catch: java.lang.Throwable -> L35
            if (r2 != r1) goto L62
            goto L8a
        L62:
            r7 = r2
            r2 = r8
            r8 = r11
            r11 = r7
        L66:
            java.lang.Boolean r11 = (java.lang.Boolean) r11     // Catch: java.lang.Throwable -> L35
            boolean r11 = r11.booleanValue()     // Catch: java.lang.Throwable -> L35
            if (r11 == 0) goto La5
            java.lang.Object r11 = r8.a     // Catch: java.lang.Throwable -> L35
            i02 r6 = defpackage.kh.n     // Catch: java.lang.Throwable -> L35
            if (r11 == r6) goto L9d
            r8.a = r6     // Catch: java.lang.Throwable -> L35
            i02 r6 = defpackage.kh.j     // Catch: java.lang.Throwable -> L35
            if (r11 == r6) goto L8b
            r0.d = r2     // Catch: java.lang.Throwable -> L35
            r0.e = r9     // Catch: java.lang.Throwable -> L35
            r0.f = r8     // Catch: java.lang.Throwable -> L35
            r0.g = r10     // Catch: java.lang.Throwable -> L35
            r0.i = r3     // Catch: java.lang.Throwable -> L35
            java.lang.Object r11 = r2.emit(r11, r0)     // Catch: java.lang.Throwable -> L35
            if (r11 != r1) goto L32
        L8a:
            return r1
        L8b:
            ih r8 = r8.c     // Catch: java.lang.Throwable -> L35
            java.lang.Throwable r8 = r8.o()     // Catch: java.lang.Throwable -> L35
            if (r8 != 0) goto L9a
            co r8 = new co     // Catch: java.lang.Throwable -> L35
            java.lang.String r11 = "Channel was closed"
            r8.<init>(r11)     // Catch: java.lang.Throwable -> L35
        L9a:
            int r11 = defpackage.mx1.a     // Catch: java.lang.Throwable -> L35
            throw r8     // Catch: java.lang.Throwable -> L35
        L9d:
            java.lang.String r8 = "`hasNext()` has not been invoked"
            java.lang.IllegalStateException r11 = new java.lang.IllegalStateException     // Catch: java.lang.Throwable -> L35
            r11.<init>(r8)     // Catch: java.lang.Throwable -> L35
            throw r11     // Catch: java.lang.Throwable -> L35
        La5:
            if (r10 == 0) goto Laa
            r9.c(r5)
        Laa:
            w82 r8 = defpackage.w82.INSTANCE
            return r8
        Lad:
            throw r8     // Catch: java.lang.Throwable -> Lae
        Lae:
            r11 = move-exception
            if (r10 == 0) goto Lc7
            boolean r10 = r8 instanceof java.util.concurrent.CancellationException
            if (r10 == 0) goto Lb8
            r5 = r8
            java.util.concurrent.CancellationException r5 = (java.util.concurrent.CancellationException) r5
        Lb8:
            if (r5 != 0) goto Lc4
            java.util.concurrent.CancellationException r5 = new java.util.concurrent.CancellationException
            java.lang.String r10 = "Channel was consumed, consumer had failed"
            r5.<init>(r10)
            r5.initCause(r8)
        Lc4:
            r9.c(r5)
        Lc7:
            throw r11
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.gw.c(kotlinx.coroutines.flow.FlowCollector, el, boolean, ss):java.lang.Object");
    }

    public static final String f(Object obj) {
        return Integer.toHexString(System.identityHashCode(obj));
    }

    public static void h(byte b2, byte b3, byte b4, byte b5, char[] cArr, int i) {
        if (!l(b3)) {
            if ((((b3 + 112) + (b2 << 28)) >> 30) == 0 && !l(b4) && !l(b5)) {
                int i2 = ((b2 & 7) << 18) | ((b3 & 63) << 12) | ((b4 & 63) << 6) | (b5 & 63);
                cArr[i] = (char) ((i2 >>> 10) + 55232);
                cArr[i + 1] = (char) ((i2 & 1023) + 56320);
                return;
            }
        }
        jj1.h("Invalid UTF-8");
    }

    public static void i(byte b2, byte b3, byte b4, char[] cArr, int i) {
        if (l(b3) || ((b2 == -32 && b3 < -96) || ((b2 == -19 && b3 >= -96) || l(b4)))) {
            jj1.h("Invalid UTF-8");
        } else {
            cArr[i] = (char) (((b2 & 15) << 12) | ((b3 & 63) << 6) | (b4 & 63));
        }
    }

    public static void j(byte b2, byte b3, char[] cArr, int i) {
        if (b2 < -62) {
            jj1.h("Invalid UTF-8: Illegal leading byte in 2 bytes utf");
        } else if (l(b3)) {
            jj1.h("Invalid UTF-8: Illegal trailing byte in 2 bytes utf");
        } else {
            cArr[i] = (char) (((b2 & 31) << 6) | (b3 & 63));
        }
    }

    public static int k(float f) {
        if (f < 1.0f) {
            return -16777216;
        }
        if (f > 99.0f) {
            return -1;
        }
        float f2 = (f + 16.0f) / 116.0f;
        float f3 = f > 8.0f ? f2 * f2 * f2 : f / 903.2963f;
        float f4 = f2 * f2 * f2;
        boolean z = f4 > 0.008856452f;
        float f5 = z ? f4 : ((f2 * 116.0f) - 16.0f) / 903.2963f;
        if (!z) {
            f4 = ((f2 * 116.0f) - 16.0f) / 903.2963f;
        }
        float[] fArr = c;
        return ColorUtils.XYZToColor(f5 * fArr[0], f3 * fArr[1], f4 * fArr[2]);
    }

    public static boolean l(byte b2) {
        return b2 > -65;
    }

    public static float n(int i) {
        float fO = o(Color.red(i));
        float fO2 = o(Color.green(i));
        float fO3 = o(Color.blue(i));
        float[] fArr = d[1];
        float f = ((fO3 * fArr[2]) + ((fO2 * fArr[1]) + (fO * fArr[0]))) / 100.0f;
        return f <= 0.008856452f ? f * 903.2963f : (((float) Math.cbrt(f)) * 116.0f) - 16.0f;
    }

    public static float o(int i) {
        float f = i / 255.0f;
        return (f <= 0.04045f ? f / 12.92f : (float) Math.pow((f + 0.055f) / 1.055f, 2.4000000953674316d)) * 100.0f;
    }

    public static Handler p() {
        return Build.VERSION.SDK_INT >= 28 ? Handler.createAsync(Looper.getMainLooper()) : new Handler(Looper.getMainLooper());
    }

    public static final Object q(Object obj, Object obj2) {
        if (obj == null) {
            return obj2;
        }
        if (obj instanceof ArrayList) {
            ((ArrayList) obj).add(obj2);
            return obj;
        }
        ArrayList arrayList = new ArrayList(4);
        arrayList.add(obj);
        arrayList.add(obj2);
        return arrayList;
    }

    public static void r(AppBarLayout appBarLayout, float f) {
        int integer = appBarLayout.getResources().getInteger(ch1.app_bar_elevation_anim_duration);
        StateListAnimator stateListAnimator = new StateListAnimator();
        long j = integer;
        stateListAnimator.addState(new int[]{R.attr.state_enabled, nf1.state_liftable, -nf1.state_lifted}, ObjectAnimator.ofFloat(appBarLayout, "elevation", qf.HUE_RED).setDuration(j));
        stateListAnimator.addState(new int[]{R.attr.state_enabled}, ObjectAnimator.ofFloat(appBarLayout, "elevation", f).setDuration(j));
        stateListAnimator.addState(new int[0], ObjectAnimator.ofFloat(appBarLayout, "elevation", qf.HUE_RED).setDuration(0L));
        appBarLayout.setStateListAnimator(stateListAnimator);
    }

    public static final String s(Continuation continuation) {
        Object rl1Var;
        if (continuation instanceof oz) {
            return ((oz) continuation).toString();
        }
        try {
            rl1Var = continuation + '@' + f(continuation);
        } catch (Throwable th) {
            rl1Var = new rl1(th);
        }
        if (sl1.a(rl1Var) != null) {
            rl1Var = continuation.getClass().getName() + '@' + f(continuation);
        }
        return (String) rl1Var;
    }

    public static final NavigationEvent t(BackEvent backEvent) {
        float touchX = backEvent.getTouchX();
        float touchY = backEvent.getTouchY();
        return new NavigationEvent(backEvent.getSwipeEdge(), backEvent.getProgress(), touchX, touchY, Build.VERSION.SDK_INT >= 36 ? backEvent.getFrameTimeMillis() : 0L);
    }

    public static float u() {
        return ((float) Math.pow(0.5689655172413793d, 3.0d)) * 100.0f;
    }

    public static void v(Object obj) {
        if (obj != null) {
            return;
        }
        cs.h("Cannot return null from a non-@Nullable @Provides method");
    }

    public static boolean w() {
        if (Build.VERSION.SDK_INT < 31) {
            return Build.DEVICE.startsWith("generic");
        }
        String str = Build.FINGERPRINT;
        return str.contains("generic") || str.contains("emulator") || Build.HARDWARE.contains("ranchu");
    }

    public static boolean x(int i) {
        return i == 2 || i == 7 || i == 3;
    }

    public static boolean y(int i, int i2) {
        if (i == 5) {
            if (i2 != 5) {
                return true;
            }
            i = 5;
        }
        if (i == 6) {
            if (i2 != 6 && i2 != 5) {
                return true;
            }
            i = 6;
        }
        if (i == 4 && i2 != 4) {
            return true;
        }
        if (i == 3 && (i2 == 2 || i2 == 7 || i2 == 1 || i2 == 8)) {
            return true;
        }
        if (i == 2) {
            return i2 == 1 || i2 == 8;
        }
        return false;
    }

    public Method d(Class cls, Field field) {
        throw new UnsupportedOperationException("Records are not supported on this JVM, this method should not be called");
    }

    public Constructor e(Class cls) {
        throw new UnsupportedOperationException("Records are not supported on this JVM, this method should not be called");
    }

    public String[] g(Class cls) {
        throw new UnsupportedOperationException("Records are not supported on this JVM, this method should not be called");
    }

    public boolean m(Class cls) {
        return false;
    }
}
