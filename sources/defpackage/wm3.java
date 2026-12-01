package defpackage;

import android.R;
import android.content.Intent;
import android.os.Bundle;
import androidx.car.app.SessionInfo;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class wm3 {
    public static final int[] a = {R.attr.targetClass, R.attr.targetId, R.attr.excludeId, R.attr.excludeClass, R.attr.targetName, R.attr.excludeName};
    public static final int[] b = {R.attr.fromScene, R.attr.toScene, R.attr.transition};
    public static final int[] c = {R.attr.interpolator, R.attr.duration, R.attr.startDelay, R.attr.matchOrder};
    public static final int[] d = {R.attr.resizeClip};
    public static final int[] e = {R.attr.transitionVisibilityMode};
    public static final int[] f = {R.attr.fadingMode};
    public static final int[] g = {R.attr.reparent, R.attr.reparentWithOverlay};
    public static final int[] h = {R.attr.slideEdge};
    public static final int[] i = {R.attr.transitionOrdering};
    public static final int[] j = {R.attr.minimumHorizontalAngle, R.attr.minimumVerticalAngle, R.attr.maximumAngle};
    public static final int[] k = {R.attr.patternPathData};

    public static final zk0 a(String str, KSerializer kSerializer) {
        kSerializer.getClass();
        return new zk0(str, new al0(kSerializer));
    }

    public static final xi b(Function2 function2) {
        return new xi(function2, h.INSTANCE, -2, ch.SUSPEND);
    }

    public static long c(long j2, long j3, long j4) {
        if (j3 <= j4) {
            if (j2 < j3) {
                return j3;
            }
            return j2 > j4 ? j4 : j2;
        }
        throw new IllegalArgumentException("Cannot coerce value to an empty range: maximum " + j4 + " is less than minimum " + j3 + '.');
    }

    public static long d(long j2, pu0 pu0Var) {
        long j3 = pu0Var.b;
        long j4 = pu0Var.a;
        if (!pu0Var.isEmpty()) {
            if (j2 < Long.valueOf(j4).longValue()) {
                return Long.valueOf(j4).longValue();
            }
            return j2 > Long.valueOf(j3).longValue() ? Long.valueOf(j3).longValue() : j2;
        }
        throw new IllegalArgumentException("Cannot coerce value to an empty range: " + pu0Var + '.');
    }

    public static SessionInfo e(Intent intent) {
        Bundle extras = intent.getExtras();
        if (extras != null) {
            Bundle bundle = extras.getBundle("androidx.car.app.extra.SESSION_INFO_BUNDLE");
            return new SessionInfo(bundle.getInt("display-type"), bundle.getString("session-id"));
        }
        jj1.h("Expected the SessionInfo to be encoded in the bind intent extras, but the extras were null.");
        return null;
    }

    public static void f(byte b2, byte b3, byte b4, byte b5, char[] cArr, int i2) {
        if (!i(b3)) {
            if ((((b3 + 112) + (b2 << 28)) >> 30) == 0 && !i(b4) && !i(b5)) {
                int i3 = ((b2 & 7) << 18) | ((b3 & 63) << 12) | ((b4 & 63) << 6) | (b5 & 63);
                cArr[i2] = (char) ((i3 >>> 10) + 55232);
                cArr[i2 + 1] = (char) ((i3 & 1023) + 56320);
                return;
            }
        }
        throw InvalidProtocolBufferException.c();
    }

    public static void g(byte b2, byte b3, byte b4, char[] cArr, int i2) {
        if (i(b3) || ((b2 == -32 && b3 < -96) || ((b2 == -19 && b3 >= -96) || i(b4)))) {
            throw InvalidProtocolBufferException.c();
        }
        cArr[i2] = (char) (((b2 & 15) << 12) | ((b3 & 63) << 6) | (b4 & 63));
    }

    public static void h(byte b2, byte b3, char[] cArr, int i2) {
        if (b2 < -62 || i(b3)) {
            throw InvalidProtocolBufferException.c();
        }
        cArr[i2] = (char) (((b2 & 31) << 6) | (b3 & 63));
    }

    public static boolean i(byte b2) {
        return b2 > -65;
    }

    public static final Object j(Object obj) {
        return obj instanceof sp ? d72.h(((sp) obj).cause) : obj;
    }

    public static final i21 k(i21 i21Var) {
        int i2 = i21Var._size;
        if (i2 == 0) {
            i21 i21Var2 = q91.a;
            i21Var2.getClass();
            return i21Var2;
        }
        i21 i21Var3 = new i21(i2);
        Object[] objArr = i21Var.elements;
        long[] jArr = i21Var.nodes;
        int i3 = i21Var.tail;
        while (i3 != Integer.MAX_VALUE) {
            int i4 = (int) ((jArr[i3] >> 31) & hv1.NodeLinkMask);
            i21Var3.f(objArr[i3]);
            i3 = i4;
        }
        return i21Var3;
    }

    public static dm0 l(int i2, int i3) {
        if (i3 > Integer.MIN_VALUE) {
            return new dm0(i2, i3 - 1, 1);
        }
        dm0.Companion.getClass();
        return dm0.d;
    }

    public static String m(hj3 hj3Var) {
        StringBuilder sb = new StringBuilder(hj3Var.f());
        for (int i2 = 0; i2 < hj3Var.f(); i2++) {
            byte bD = hj3Var.d(i2);
            if (bD == 34) {
                sb.append("\\\"");
            } else if (bD == 39) {
                sb.append("\\'");
            } else if (bD != 92) {
                switch (bD) {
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
                        if (bD < 32 || bD > 126) {
                            sb.append('\\');
                            sb.append((char) (((bD >>> 6) & 3) + 48));
                            sb.append((char) (((bD >>> 3) & 7) + 48));
                            sb.append((char) ((bD & 7) + 48));
                        } else {
                            sb.append((char) bD);
                        }
                        break;
                }
            } else {
                sb.append("\\\\");
            }
        }
        return sb.toString();
    }

    public static void n(int i2, int i3) {
        String strP;
        if (i2 < 0 || i2 >= i3) {
            if (i2 < 0) {
                strP = pl0.P("%s (%s) must not be negative", "index", Integer.valueOf(i2));
            } else {
                if (i3 < 0) {
                    jj1.h(b2.j(i3, "negative size: "));
                    return;
                }
                strP = pl0.P("%s (%s) must be less than size (%s)", "index", Integer.valueOf(i2), Integer.valueOf(i3));
            }
            throw new IndexOutOfBoundsException(strP);
        }
    }

    public static void p(int i2, int i3) {
        if (i2 < 0 || i2 > i3) {
            v20.h(v(i2, i3, "index"));
        }
    }

    public static void s(int i2, int i3, int i4) {
        String strV;
        if (i2 < 0 || i3 < i2 || i3 > i4) {
            if (i2 < 0 || i2 > i4) {
                strV = v(i2, i4, "start index");
            } else {
                strV = (i3 < 0 || i3 > i4) ? v(i3, i4, "end index") : pl0.P("end index (%s) must not be less than start index (%s)", Integer.valueOf(i3), Integer.valueOf(i2));
            }
            throw new IndexOutOfBoundsException(strV);
        }
    }

    public static String v(int i2, int i3, String str) {
        if (i2 < 0) {
            return pl0.P("%s (%s) must not be negative", str, Integer.valueOf(i2));
        }
        if (i3 >= 0) {
            return pl0.P("%s (%s) must not be greater than size (%s)", str, Integer.valueOf(i2), Integer.valueOf(i3));
        }
        jj1.h(b2.j(i3, "negative size: "));
        return null;
    }

    public void o(nh3 nh3Var, nh3 nh3Var2) {
        nh3Var.b = nh3Var2;
    }

    public void q(nh3 nh3Var, Thread thread) {
        nh3Var.a = thread;
    }

    public boolean r(pi3 pi3Var, ed3 ed3Var, ed3 ed3Var2) {
        synchronized (pi3Var) {
            try {
                if (pi3Var.b != ed3Var) {
                    return false;
                }
                pi3Var.b = ed3Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public boolean t(pi3 pi3Var, Object obj, Object obj2) {
        synchronized (pi3Var) {
            try {
                if (pi3Var.a != obj) {
                    return false;
                }
                pi3Var.a = obj2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public boolean u(pi3 pi3Var, nh3 nh3Var, nh3 nh3Var2) {
        synchronized (pi3Var) {
            try {
                if (pi3Var.c != nh3Var) {
                    return false;
                }
                pi3Var.c = nh3Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
