package defpackage;

import android.app.RemoteInput;
import android.content.Context;
import android.os.Build;
import android.view.View;
import android.view.ViewGroup;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import java.lang.reflect.Array;
import java.lang.reflect.InvocationTargetException;
import java.math.BigDecimal;
import java.nio.ByteBuffer;
import java.util.Arrays;
import java.util.Collection;
import java.util.Iterator;
import java.util.NoSuchElementException;
import java.util.Set;
import java.util.logging.Level;
import java.util.logging.Logger;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class pl0 {
    public static Context a;
    public static Boolean b;
    public static final Object[] c = new Object[0];
    public static final Object d = new Object();
    public static boolean e;
    public static int f;

    public static BigDecimal B(String str) {
        c(str);
        BigDecimal bigDecimal = new BigDecimal(str);
        if (Math.abs(bigDecimal.scale()) < 10000) {
            return bigDecimal;
        }
        throw new NumberFormatException("Number has unsupported scale: ".concat(str));
    }

    public static int E(int i, int i2, int i3, ByteBuffer byteBuffer) {
        byte b2;
        int i4;
        byte b3;
        int i5;
        int i6 = i2;
        if (i != 0) {
            if (i6 >= i3) {
                return i;
            }
            byte b4 = (byte) i;
            if (b4 < -32) {
                if (b4 < -62) {
                    return -1;
                }
                int i7 = i6 + 1;
                if (byteBuffer.get(i6) > -65) {
                    return -1;
                }
                i6 = i7;
            } else if (b4 < -16) {
                byte b5 = (byte) (~(i >> 8));
                if (b5 == 0) {
                    i5 = i6 + 1;
                    b3 = byteBuffer.get(i6);
                    if (i5 >= i3) {
                        return x92.d(b4, b3);
                    }
                } else {
                    b3 = b5;
                    i5 = i6;
                }
                if (b3 > -65) {
                    return -1;
                }
                if (b4 == -32 && b3 < -96) {
                    return -1;
                }
                if (b4 == -19 && b3 >= -96) {
                    return -1;
                }
                i6 = i5 + 1;
                if (byteBuffer.get(i5) > -65) {
                    return -1;
                }
            } else {
                byte b6 = (byte) (~(i >> 8));
                if (b6 == 0) {
                    i4 = i6 + 1;
                    b6 = byteBuffer.get(i6);
                    if (i4 >= i3) {
                        return x92.d(b4, b6);
                    }
                    b2 = 0;
                } else {
                    b2 = (byte) (i >> 16);
                    i4 = i6;
                }
                if (b2 == 0) {
                    int i8 = i4 + 1;
                    byte b7 = byteBuffer.get(i4);
                    if (i8 >= i3) {
                        return x92.e(b4, b6, b7);
                    }
                    b2 = b7;
                    i4 = i8;
                }
                if (b6 > -65) {
                    return -1;
                }
                if ((((b6 + 112) + (b4 << 28)) >> 30) != 0 || b2 > -65) {
                    return -1;
                }
                i6 = i4 + 1;
                if (byteBuffer.get(i4) > -65) {
                    return -1;
                }
            }
        }
        pl0 pl0Var = x92.a;
        int i9 = i3 - 7;
        int i10 = i6;
        while (i10 < i9 && (byteBuffer.getLong(i10) & (-9187201950435737472L)) == 0) {
            i10 += 8;
        }
        int i11 = (i10 - i6) + i6;
        while (i11 < i3) {
            int i12 = i11 + 1;
            byte b8 = byteBuffer.get(i11);
            if (b8 >= 0) {
                i11 = i12;
            } else if (b8 < -32) {
                if (i12 >= i3) {
                    return b8;
                }
                if (b8 < -62 || byteBuffer.get(i12) > -65) {
                    return -1;
                }
                i11 += 2;
            } else if (b8 < -16) {
                if (i12 >= i3 - 1) {
                    return x92.f(b8, i12, i3 - i12, byteBuffer);
                }
                int i13 = i11 + 2;
                byte b9 = byteBuffer.get(i12);
                if (b9 > -65) {
                    return -1;
                }
                if (b8 == -32 && b9 < -96) {
                    return -1;
                }
                if ((b8 == -19 && b9 >= -96) || byteBuffer.get(i13) > -65) {
                    return -1;
                }
                i11 += 3;
            } else {
                if (i12 >= i3 - 2) {
                    return x92.f(b8, i12, i3 - i12, byteBuffer);
                }
                int i14 = i11 + 2;
                byte b10 = byteBuffer.get(i12);
                if (b10 > -65) {
                    return -1;
                }
                if ((((b10 + 112) + (b8 << 28)) >> 30) != 0) {
                    return -1;
                }
                int i15 = i11 + 3;
                if (byteBuffer.get(i14) > -65) {
                    return -1;
                }
                i11 += 4;
                if (byteBuffer.get(i15) > -65) {
                    return -1;
                }
            }
        }
        return 0;
    }

    public static final Object[] H(Collection collection) {
        int size = collection.size();
        if (size != 0) {
            Iterator it = collection.iterator();
            if (it.hasNext()) {
                Object[] objArrCopyOf = new Object[size];
                int i = 0;
                while (true) {
                    int i2 = i + 1;
                    objArrCopyOf[i] = it.next();
                    if (i2 >= objArrCopyOf.length) {
                        if (!it.hasNext()) {
                            return objArrCopyOf;
                        }
                        int i3 = ((i2 * 3) + 1) >>> 1;
                        if (i3 <= i2) {
                            i3 = 2147483645;
                            if (i2 >= 2147483645) {
                                throw new OutOfMemoryError();
                            }
                        }
                        objArrCopyOf = Arrays.copyOf(objArrCopyOf, i3);
                    } else if (!it.hasNext()) {
                        return Arrays.copyOf(objArrCopyOf, i2);
                    }
                    i = i2;
                }
            }
        }
        return c;
    }

    public static final Object[] I(Collection collection, Object[] objArr) {
        Object[] objArrCopyOf;
        int size = collection.size();
        int i = 0;
        if (size != 0) {
            Iterator it = collection.iterator();
            if (it.hasNext()) {
                if (size <= objArr.length) {
                    objArrCopyOf = objArr;
                } else {
                    Object objNewInstance = Array.newInstance(objArr.getClass().getComponentType(), size);
                    objNewInstance.getClass();
                    objArrCopyOf = (Object[]) objNewInstance;
                }
                while (true) {
                    int i2 = i + 1;
                    objArrCopyOf[i] = it.next();
                    if (i2 >= objArrCopyOf.length) {
                        if (!it.hasNext()) {
                            return objArrCopyOf;
                        }
                        int i3 = ((i2 * 3) + 1) >>> 1;
                        if (i3 <= i2) {
                            i3 = 2147483645;
                            if (i2 >= 2147483645) {
                                throw new OutOfMemoryError();
                            }
                        }
                        objArrCopyOf = Arrays.copyOf(objArrCopyOf, i3);
                    } else if (!it.hasNext()) {
                        if (objArrCopyOf != objArr) {
                            return Arrays.copyOf(objArrCopyOf, i2);
                        }
                        objArr[i2] = null;
                        return objArr;
                    }
                    i = i2;
                }
            } else if (objArr.length > 0) {
                objArr[0] = null;
            }
        } else if (objArr.length > 0) {
            objArr[0] = null;
            return objArr;
        }
        return objArr;
    }

    public static Object L(Function2 function2, Object obj, Continuation continuation) {
        function2.getClass();
        CoroutineContext context = continuation.getContext();
        Continuation nm0Var = context == h.INSTANCE ? new nm0(continuation) : new om0(continuation, context);
        d72.e(2, function2);
        return function2.invoke(obj, nm0Var);
    }

    public static String M(String str, Object... objArr) {
        int length;
        int iIndexOf;
        StringBuilder sb = new StringBuilder(str.length() + (objArr.length * 16));
        int i = 0;
        int i2 = 0;
        while (true) {
            length = objArr.length;
            if (i >= length || (iIndexOf = str.indexOf("%s", i2)) == -1) {
                break;
            }
            sb.append((CharSequence) str, i2, iIndexOf);
            sb.append(O(objArr[i]));
            i2 = iIndexOf + 2;
            i++;
        }
        sb.append((CharSequence) str, i2, str.length());
        if (i < length) {
            String str2 = " [";
            while (i < objArr.length) {
                sb.append(str2);
                sb.append(O(objArr[i]));
                i++;
                str2 = ", ";
            }
            sb.append(']');
        }
        return sb.toString();
    }

    public static void N(int i, int i2) {
        String strY;
        if (i < 0 || i >= i2) {
            if (i < 0) {
                strY = im0.y("%s (%s) must not be negative", "index", Integer.valueOf(i));
            } else {
                if (i2 < 0) {
                    jj1.h(b2.j(i2, "negative size: "));
                    return;
                }
                strY = im0.y("%s (%s) must be less than size (%s)", "index", Integer.valueOf(i), Integer.valueOf(i2));
            }
            throw new IndexOutOfBoundsException(strY);
        }
    }

    public static String O(Object obj) {
        if (obj == null) {
            return "null";
        }
        try {
            return obj.toString();
        } catch (Exception e2) {
            String name = obj.getClass().getName();
            String hexString = Integer.toHexString(System.identityHashCode(obj));
            StringBuilder sb = new StringBuilder(name.length() + 1 + String.valueOf(hexString).length());
            sb.append(name);
            sb.append("@");
            sb.append(hexString);
            String string = sb.toString();
            Logger.getLogger("com.google.common.base.Strings").logp(Level.WARNING, "com.google.common.base.Strings", "lenientToString", "Exception during lenientFormat for ".concat(string), (Throwable) e2);
            String name2 = e2.getClass().getName();
            StringBuilder sb2 = new StringBuilder(string.length() + 8 + name2.length() + 1);
            sb2.append("<");
            sb2.append(string);
            sb2.append(" threw ");
            sb2.append(name2);
            sb2.append(">");
            return sb2.toString();
        }
    }

    public static String P(String str, Object... objArr) {
        int length;
        int iIndexOf;
        StringBuilder sb = new StringBuilder(str.length() + (objArr.length * 16));
        int i = 0;
        int i2 = 0;
        while (true) {
            length = objArr.length;
            if (i >= length || (iIndexOf = str.indexOf("%s", i2)) == -1) {
                break;
            }
            sb.append((CharSequence) str, i2, iIndexOf);
            sb.append(T(objArr[i]));
            i2 = iIndexOf + 2;
            i++;
        }
        sb.append((CharSequence) str, i2, str.length());
        if (i < length) {
            String str2 = " [";
            while (i < objArr.length) {
                sb.append(str2);
                sb.append(T(objArr[i]));
                i++;
                str2 = ", ";
            }
            sb.append(']');
        }
        return sb.toString();
    }

    public static void Q(int i, int i2) {
        if (i < 0 || i > i2) {
            v20.h(S(i, i2, "index"));
        }
    }

    public static void R(int i, int i2, int i3) {
        String strS;
        if (i < 0 || i2 < i || i2 > i3) {
            if (i < 0 || i > i3) {
                strS = S(i, i3, "start index");
            } else {
                strS = (i2 < 0 || i2 > i3) ? S(i2, i3, "end index") : im0.y("end index (%s) must not be less than start index (%s)", Integer.valueOf(i2), Integer.valueOf(i));
            }
            throw new IndexOutOfBoundsException(strS);
        }
    }

    public static String S(int i, int i2, String str) {
        if (i < 0) {
            return im0.y("%s (%s) must not be negative", str, Integer.valueOf(i));
        }
        if (i2 >= 0) {
            return im0.y("%s (%s) must not be greater than size (%s)", str, Integer.valueOf(i), Integer.valueOf(i2));
        }
        jj1.h(b2.j(i2, "negative size: "));
        return null;
    }

    public static String T(Object obj) {
        if (obj == null) {
            return "null";
        }
        try {
            return obj.toString();
        } catch (Exception e2) {
            String strQ = b2.q(obj.getClass().getName(), "@", Integer.toHexString(System.identityHashCode(obj)));
            Logger.getLogger("com.google.common.base.Strings").logp(Level.WARNING, "com.google.common.base.Strings", "lenientToString", "Exception during lenientFormat for ".concat(strQ), (Throwable) e2);
            return "<" + strQ + " threw " + e2.getClass().getName() + ">";
        }
    }

    public static void c(String str) {
        if (str.length() <= 10000) {
            return;
        }
        throw new NumberFormatException("Number string too large: " + str.substring(0, 30) + "...");
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static Continuation d(Continuation continuation, Continuation continuation2, Function2 function2) {
        function2.getClass();
        if (function2 instanceof je) {
            return ((je) function2).e(continuation, continuation2);
        }
        CoroutineContext context = continuation2.getContext();
        return context == h.INSTANCE ? new lm0(continuation2, continuation, function2) : new mm0(continuation2, context, function2, continuation);
    }

    public static String f(ByteBuffer byteBuffer, int i, int i2) throws InvalidProtocolBufferException {
        if ((i | i2 | ((byteBuffer.limit() - i) - i2)) < 0) {
            throw new ArrayIndexOutOfBoundsException(String.format("buffer limit=%d, index=%d, limit=%d", Integer.valueOf(byteBuffer.limit()), Integer.valueOf(i), Integer.valueOf(i2)));
        }
        int i3 = i + i2;
        char[] cArr = new char[i2];
        int i4 = 0;
        while (i < i3) {
            byte b2 = byteBuffer.get(i);
            if (b2 < 0) {
                break;
            }
            i++;
            cArr[i4] = (char) b2;
            i4++;
        }
        int i5 = i4;
        while (i < i3) {
            int i6 = i + 1;
            byte b3 = byteBuffer.get(i);
            if (b3 >= 0) {
                int i7 = i5 + 1;
                cArr[i5] = (char) b3;
                while (i6 < i3) {
                    byte b4 = byteBuffer.get(i6);
                    if (b4 < 0) {
                        break;
                    }
                    i6++;
                    cArr[i7] = (char) b4;
                    i7++;
                }
                i5 = i7;
                i = i6;
            } else if (b3 < -32) {
                if (i6 >= i3) {
                    throw InvalidProtocolBufferException.c();
                }
                i += 2;
                wm3.h(b3, byteBuffer.get(i6), cArr, i5);
                i5++;
            } else if (b3 < -16) {
                if (i6 >= i3 - 1) {
                    throw InvalidProtocolBufferException.c();
                }
                int i8 = i + 2;
                i += 3;
                wm3.g(b3, byteBuffer.get(i6), byteBuffer.get(i8), cArr, i5);
                i5++;
            } else {
                if (i6 >= i3 - 2) {
                    throw InvalidProtocolBufferException.c();
                }
                byte b5 = byteBuffer.get(i6);
                int i9 = i + 3;
                byte b6 = byteBuffer.get(i + 2);
                i += 4;
                wm3.f(b3, b5, b6, byteBuffer.get(i9), cArr, i5);
                i5 += 2;
            }
        }
        return new String(cArr, 0, i5);
    }

    public static void i(ByteBuffer byteBuffer, String str) {
        int length = str.length();
        int iPosition = byteBuffer.position();
        int i = 0;
        while (i < length) {
            try {
                char cCharAt = str.charAt(i);
                if (cCharAt >= 128) {
                    break;
                }
                byteBuffer.put(iPosition + i, (byte) cCharAt);
                i++;
            } catch (IndexOutOfBoundsException unused) {
            }
        }
        if (i == length) {
            byteBuffer.position(iPosition + i);
            return;
        }
        iPosition += i;
        while (i < length) {
            char cCharAt2 = str.charAt(i);
            if (cCharAt2 < 128) {
                byteBuffer.put(iPosition, (byte) cCharAt2);
            } else if (cCharAt2 < 2048) {
                int i2 = iPosition + 1;
                try {
                    byteBuffer.put(iPosition, (byte) ((cCharAt2 >>> 6) | 192));
                    byteBuffer.put(i2, (byte) ((cCharAt2 & '?') | 128));
                    iPosition = i2;
                } catch (IndexOutOfBoundsException unused2) {
                    iPosition = i2;
                }
            } else {
                if (cCharAt2 >= 55296 && 57343 >= cCharAt2) {
                    int i3 = i + 1;
                    if (i3 != length) {
                        try {
                            char cCharAt3 = str.charAt(i3);
                            if (Character.isSurrogatePair(cCharAt2, cCharAt3)) {
                                int codePoint = Character.toCodePoint(cCharAt2, cCharAt3);
                                int i4 = iPosition + 1;
                                try {
                                    byteBuffer.put(iPosition, (byte) ((codePoint >>> 18) | 240));
                                    int i5 = iPosition + 2;
                                    try {
                                        byteBuffer.put(i4, (byte) (((codePoint >>> 12) & 63) | 128));
                                        iPosition += 3;
                                        byteBuffer.put(i5, (byte) (((codePoint >>> 6) & 63) | 128));
                                        byteBuffer.put(iPosition, (byte) ((codePoint & 63) | 128));
                                        i = i3;
                                    } catch (IndexOutOfBoundsException unused3) {
                                        i = i3;
                                        iPosition = i5;
                                    }
                                } catch (IndexOutOfBoundsException unused4) {
                                    iPosition = i4;
                                    i = i3;
                                }
                            } else {
                                i = i3;
                            }
                        } catch (IndexOutOfBoundsException unused5) {
                        }
                        i = i3;
                        my1.g(str.charAt(i), Math.max(i, (iPosition - byteBuffer.position()) + 1) + byteBuffer.position());
                        return;
                    }
                    throw new w92(i, length);
                }
                int i6 = iPosition + 1;
                byteBuffer.put(iPosition, (byte) ((cCharAt2 >>> '\f') | 224));
                iPosition += 2;
                byteBuffer.put(i6, (byte) (((cCharAt2 >>> 6) & 63) | 128));
                byteBuffer.put(iPosition, (byte) ((cCharAt2 & '?') | 128));
            }
            i++;
            iPosition++;
        }
        byteBuffer.position(iPosition);
    }

    /* JADX WARN: Code duplicated, block: B:27:0x005d  */
    /* JADX WARN: Code duplicated, block: B:33:0x0074  */
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Object k(Flow flow, ss ssVar) {
        ta0 ta0Var;
        oj1 oj1Var;
        a e2;
        sa0 sa0Var;
        if (ssVar instanceof ta0) {
            ta0Var = (ta0) ssVar;
            int i = ta0Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                ta0Var.g = i - Integer.MIN_VALUE;
            } else {
                ta0Var = new ta0(ssVar);
            }
        } else {
            ta0Var = new ta0(ssVar);
        }
        Object obj = ta0Var.f;
        Object obj2 = qt.COROUTINE_SUSPENDED;
        int i2 = ta0Var.g;
        if (i2 == 0) {
            d72.y(obj);
            oj1 oj1Var2 = new oj1();
            oj1Var2.element = e81.NULL;
            sa0 sa0Var2 = new sa0(oj1Var2, (byte) 0);
            try {
                ta0Var.d = oj1Var2;
                ta0Var.e = sa0Var2;
                ta0Var.g = 1;
                if (flow.collect(sa0Var2, ta0Var) == obj2) {
                    return obj2;
                }
                oj1Var = oj1Var2;
            } catch (a e3) {
                oj1Var = oj1Var2;
                e2 = e3;
                sa0Var = sa0Var2;
                if (e2.owner == sa0Var) {
                    throw e2;
                }
                CoroutineContext coroutineContext = ta0Var.b;
                coroutineContext.getClass();
                in0.b(coroutineContext);
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            sa0Var = ta0Var.e;
            oj1Var = ta0Var.d;
            try {
                d72.y(obj);
            } catch (a e4) {
                e2 = e4;
                if (e2.owner == sa0Var) {
                    throw e2;
                }
                CoroutineContext coroutineContext2 = ta0Var.b;
                coroutineContext2.getClass();
                in0.b(coroutineContext2);
            }
        }
        Object obj3 = oj1Var.element;
        if (obj3 != e81.NULL) {
            return obj3;
        }
        throw new NoSuchElementException("Expected at least one element");
    }

    public static RemoteInput l(androidx.core.app.RemoteInput remoteInput) {
        Set<String> allowedDataTypes;
        RemoteInput.Builder builderAddExtras = new RemoteInput.Builder(remoteInput.getResultKey()).setLabel(remoteInput.getLabel()).setChoices(remoteInput.getChoices()).setAllowFreeFormInput(remoteInput.getAllowFreeFormInput()).addExtras(remoteInput.getExtras());
        if (Build.VERSION.SDK_INT >= 26 && (allowedDataTypes = remoteInput.getAllowedDataTypes()) != null) {
            Iterator<String> it = allowedDataTypes.iterator();
            while (it.hasNext()) {
                e1.O(builderAddExtras, it.next());
            }
        }
        if (Build.VERSION.SDK_INT >= 29) {
            ua.A(builderAddExtras, remoteInput.getEditChoicesBeforeSending());
        }
        return builderAddExtras.build();
    }

    public static final void u(Throwable th, CoroutineContext coroutineContext) throws IllegalAccessException, InvocationTargetException {
        Throwable runtimeException;
        Iterator it = dt.a.iterator();
        while (it.hasNext()) {
            try {
                ((o6) ((ct) it.next())).F(th);
            } catch (Throwable unused) {
                return;
            }
        }
        try {
            e03.a(th, new qy(coroutineContext));
        } catch (Throwable unused2) {
        }
        Thread threadCurrentThread = Thread.currentThread();
        threadCurrentThread.getUncaughtExceptionHandler().uncaughtException(threadCurrentThread, th);
    }

    public static Continuation v(Continuation continuation) {
        continuation.getClass();
        ss ssVar = continuation instanceof ss ? (ss) continuation : null;
        if (ssVar == null || (continuation = ssVar.c) != null) {
            return continuation;
        }
        e eVar = (e) ssVar.getContext().get(e.Key);
        Continuation ozVar = eVar != null ? new oz((at) eVar, ssVar) : ssVar;
        ssVar.c = ozVar;
        return ozVar;
    }

    public static synchronized boolean x(Context context) {
        Boolean boolValueOf;
        Boolean bool;
        Context applicationContext = context.getApplicationContext();
        Context context2 = a;
        if (context2 != null && (bool = b) != null && context2 == applicationContext) {
            return bool.booleanValue();
        }
        b = null;
        if (uy1.e()) {
            boolValueOf = Boolean.valueOf(applicationContext.getPackageManager().isInstantApp());
            b = boolValueOf;
        } else {
            try {
                context.getClassLoader().loadClass("com.google.android.instantapps.supervisor.InstantAppsRuntime");
                boolValueOf = Boolean.TRUE;
                b = boolValueOf;
            } catch (ClassNotFoundException unused) {
                boolValueOf = Boolean.FALSE;
                b = boolValueOf;
            }
        }
        a = applicationContext;
        return boolValueOf.booleanValue();
    }

    public boolean A(int i, int i2, byte[] bArr) {
        return D(0, bArr, i, i2) == 0;
    }

    public int C(int i, int i2, int i3, ByteBuffer byteBuffer) {
        if (!byteBuffer.hasArray()) {
            return byteBuffer.isDirect() ? F(i, i2, i3, byteBuffer) : E(i, i2, i3, byteBuffer);
        }
        int iArrayOffset = byteBuffer.arrayOffset();
        return D(i, byteBuffer.array(), i2 + iArrayOffset, iArrayOffset + i3);
    }

    public abstract int D(int i, byte[] bArr, int i2, int i3);

    public abstract int F(int i, int i2, int i3, ByteBuffer byteBuffer);

    public abstract boolean G(View view, float f2);

    public abstract void J(ViewGroup.MarginLayoutParams marginLayoutParams, int i);

    public abstract void K(ViewGroup.MarginLayoutParams marginLayoutParams, int i, int i2);

    public abstract int a(ViewGroup.MarginLayoutParams marginLayoutParams);

    public abstract float b(int i);

    public abstract String e(int i, int i2, byte[] bArr);

    public abstract String g(ByteBuffer byteBuffer, int i, int i2);

    public abstract int h(String str, byte[] bArr, int i, int i2);

    public abstract void j(ByteBuffer byteBuffer, String str);

    public abstract int m(ViewGroup.MarginLayoutParams marginLayoutParams);

    public abstract int n();

    public abstract int o();

    public abstract int p();

    public abstract int q();

    public abstract int r(View view);

    public abstract int s(CoordinatorLayout coordinatorLayout);

    public abstract int t();

    public abstract boolean w(float f2);

    public abstract boolean y(View view);

    public abstract boolean z(float f2, float f3);
}
