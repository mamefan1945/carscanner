package defpackage;

import android.content.Context;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Set;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class uy1 {
    public static volatile q03 a;
    public static final i02 b = new i02("NO_OWNER");
    public static final wx2 c = new wx2(21);

    public static void a(StringBuilder sb, Object obj, Function1 function1) {
        if (function1 != null) {
            sb.append((CharSequence) function1.invoke(obj));
            return;
        }
        if (obj == null ? true : obj instanceof CharSequence) {
            sb.append((CharSequence) obj);
        } else if (obj instanceof Character) {
            sb.append(((Character) obj).charValue());
        } else {
            sb.append((CharSequence) obj.toString());
        }
    }

    public static final void b(int i) {
        if (i >= 1) {
            return;
        }
        p5.i(b2.j(i, "Expected positive parallelism level, but got "));
    }

    public static Set c() {
        try {
            Object objInvoke = Class.forName("android.text.EmojiConsistency").getMethod("getEmojiConsistencySet", null).invoke(null, null);
            if (objInvoke == null) {
                return Collections.EMPTY_SET;
            }
            Set set = (Set) objInvoke;
            Iterator it = set.iterator();
            while (it.hasNext()) {
                if (!(it.next() instanceof int[])) {
                    return Collections.EMPTY_SET;
                }
            }
            return set;
        } catch (Throwable unused) {
            return Collections.EMPTY_SET;
        }
    }

    public static final int d(Bundle bundle, String str) {
        int i = bundle.getInt(str, Integer.MIN_VALUE);
        if (i != Integer.MIN_VALUE || bundle.getInt(str, Integer.MAX_VALUE) != Integer.MAX_VALUE) {
            return i;
        }
        pw2.g(str);
        throw null;
    }

    public static boolean e() {
        return Build.VERSION.SDK_INT >= 26;
    }

    public static final boolean f(Bundle bundle, String str) {
        str.getClass();
        return bundle.containsKey(str) && bundle.get(str) == null;
    }

    public static String g(String str) {
        StringBuilder sb = new StringBuilder();
        sb.append((CharSequence) "");
        is0 is0Var = new is0(str);
        int i = 0;
        while (is0Var.hasNext()) {
            String strConcat = (String) is0Var.next();
            strConcat.getClass();
            if (!ty1.x(strConcat)) {
                strConcat = "    ".concat(strConcat);
            } else if (strConcat.length() < 4) {
                strConcat = "    ";
            }
            i++;
            if (i > 1) {
                sb.append((CharSequence) "\n");
            }
            a(sb, strConcat, null);
        }
        sb.append((CharSequence) "");
        return sb.toString();
    }

    public static Object h(Parcel parcel) {
        Parcelable.Creator creator = Bundle.CREATOR;
        if (parcel.readInt() != 0) {
            return creator.createFromParcel(parcel);
        }
        return null;
    }

    public static final kv0 i(Bundle bundle) {
        kv0 kv0Var = new kv0(bundle.size());
        for (String str : bundle.keySet()) {
            str.getClass();
            kv0Var.put(str, bundle.get(str));
        }
        return kv0Var.b();
    }

    public static String j(String str) {
        Comparable comparable;
        String strSubstring;
        List listZ = ty1.z(str);
        ArrayList arrayList = new ArrayList();
        for (Object obj : listZ) {
            if (!ty1.x((String) obj)) {
                arrayList.add(obj);
            }
        }
        ArrayList arrayList2 = new ArrayList(wo.z(arrayList, 10));
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            Object obj2 = arrayList.get(i2);
            i2++;
            String str2 = (String) obj2;
            int length = str2.length();
            int length2 = 0;
            while (true) {
                if (length2 >= length) {
                    length2 = -1;
                    break;
                }
                if (!px2.l(str2.charAt(length2))) {
                    break;
                }
                length2++;
            }
            if (length2 == -1) {
                length2 = str2.length();
            }
            arrayList2.add(Integer.valueOf(length2));
        }
        Iterator it = arrayList2.iterator();
        if (it.hasNext()) {
            comparable = (Comparable) it.next();
            while (it.hasNext()) {
                Comparable comparable2 = (Comparable) it.next();
                if (comparable.compareTo(comparable2) > 0) {
                    comparable = comparable2;
                }
            }
        } else {
            comparable = null;
        }
        Integer num = (Integer) comparable;
        int iIntValue = num != null ? num.intValue() : 0;
        int length3 = str.length();
        listZ.size();
        int size2 = listZ.size() - 1;
        ArrayList arrayList3 = new ArrayList();
        for (Object obj3 : listZ) {
            int i3 = i + 1;
            if (i < 0) {
                vo.q();
                throw null;
            }
            String str3 = (String) obj3;
            if ((i == 0 || i == size2) && ty1.x(str3)) {
                strSubstring = null;
            } else {
                str3.getClass();
                if (iIntValue < 0) {
                    p5.i(b2.k(iIntValue, "Requested character count ", " is less than zero."));
                    return null;
                }
                int length4 = str3.length();
                if (iIntValue <= length4) {
                    length4 = iIntValue;
                }
                strSubstring = str3.substring(length4);
            }
            if (strSubstring != null) {
                arrayList3.add(strSubstring);
            }
            i = i3;
        }
        StringBuilder sb = new StringBuilder(length3);
        uo.J(arrayList3, sb, "\n", "", "", "...", null);
        return sb.toString();
    }

    public static String k(String str) {
        if (ty1.x("|")) {
            jj1.h("marginPrefix must be non-blank string.");
            return null;
        }
        List listZ = ty1.z(str);
        int length = str.length();
        listZ.size();
        int size = listZ.size() - 1;
        ArrayList arrayList = new ArrayList();
        int i = 0;
        for (Object obj : listZ) {
            int i2 = i + 1;
            if (i < 0) {
                vo.q();
                throw null;
            }
            String str2 = (String) obj;
            if ((i == 0 || i == size) && ty1.x(str2)) {
                str2 = null;
            } else {
                int length2 = str2.length();
                int i3 = 0;
                while (true) {
                    if (i3 >= length2) {
                        i3 = -1;
                        break;
                    }
                    if (!px2.l(str2.charAt(i3))) {
                        break;
                    }
                    i3++;
                }
                String strSubstring = (i3 != -1 && str2.startsWith("|", i3)) ? str2.substring("|".length() + i3) : null;
                if (strSubstring != null) {
                    str2 = strSubstring;
                }
            }
            if (str2 != null) {
                arrayList.add(str2);
            }
            i = i2;
        }
        StringBuilder sb = new StringBuilder(length);
        uo.J(arrayList, sb, "\n", "", "", "...", null);
        return sb.toString();
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Object l(CoroutineContext coroutineContext, Object obj, Object obj2, Function2 function2, Continuation continuation) throws Throwable {
        gl glVar;
        Object objC;
        Object objInvoke;
        if (continuation instanceof gl) {
            glVar = (gl) continuation;
            int i = glVar.i;
            if ((i & Integer.MIN_VALUE) != 0) {
                glVar.i = i - Integer.MIN_VALUE;
            } else {
                glVar = new gl(continuation);
            }
        } else {
            glVar = new gl(continuation);
        }
        Object obj3 = glVar.h;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = glVar.i;
        if (i2 != 0) {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            Object obj4 = glVar.g;
            CoroutineContext coroutineContext2 = glVar.f;
            try {
                d72.y(obj3);
                objC = obj4;
                coroutineContext = coroutineContext2;
                b22.a(coroutineContext, objC);
                return obj3;
            } catch (Throwable th) {
                objC = obj4;
                coroutineContext = coroutineContext2;
                th = th;
                b22.a(coroutineContext, objC);
                throw th;
            }
        }
        d72.y(obj3);
        objC = b22.c(coroutineContext, obj2);
        try {
            glVar.d = coroutineContext;
            glVar.e = obj;
            glVar.f = coroutineContext;
            glVar.g = objC;
            glVar.i = 1;
            lx1 lx1Var = new lx1(glVar, coroutineContext);
            if (b2.A(function2)) {
                d72.e(2, function2);
                objInvoke = function2.invoke(obj, lx1Var);
            } else {
                objInvoke = pl0.L(function2, obj, lx1Var);
            }
            obj3 = objInvoke;
            if (obj3 == qtVar) {
                return qtVar;
            }
            b22.a(coroutineContext, objC);
            return obj3;
        } catch (Throwable th2) {
            th = th2;
            b22.a(coroutineContext, objC);
            throw th;
        }
    }

    public static byte m(Boolean bool) {
        if (bool != null) {
            return !bool.booleanValue() ? (byte) 0 : (byte) 1;
        }
        return (byte) -1;
    }

    public static String n(f83 f83Var) {
        StringBuilder sb = new StringBuilder(f83Var.g());
        for (int i = 0; i < f83Var.g(); i++) {
            byte bD = f83Var.d(i);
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

    public static q03 o(Context context) {
        if (a == null) {
            synchronized (uy1.class) {
                try {
                    if (a == null) {
                        xq2 xq2Var = is2.e.b;
                        nv2 nv2Var = new nv2();
                        xq2Var.getClass();
                        a = (q03) new rp2(xq2Var, context, nv2Var).d(context, false);
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        return a;
    }

    public static void p(int i, Object[] objArr) {
        for (int i2 = 0; i2 < i; i2++) {
            if (objArr[i2] == null) {
                cs.h(b2.j(i2, "at index "));
                return;
            }
        }
    }

    public static Boolean q(byte b2) {
        if (b2 == 0) {
            return Boolean.FALSE;
        }
        if (b2 != 1) {
            return null;
        }
        return Boolean.TRUE;
    }
}
