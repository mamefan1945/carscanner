package defpackage;

import android.content.Context;
import android.content.SharedPreferences;
import android.graphics.Matrix;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.text.TextUtils;
import android.util.Log;
import android.widget.ImageView;
import androidx.navigation.NavOptions;
import com.google.android.material.floatingactionbutton.FloatingActionButton;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.ServiceConfigurationError;
import java.util.logging.Level;
import java.util.logging.Logger;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ia3 {
    public static final i02 a = new i02("NONE");
    public static final i02 b = new i02("PENDING");
    public static boolean c = true;
    public static Boolean d;

    public static final xx1 a(Object obj) {
        if (obj == null) {
            obj = e81.NULL;
        }
        return new xx1(obj);
    }

    public static void b(ImageView imageView, Matrix matrix) {
        if (Build.VERSION.SDK_INT >= 29) {
            ua.a(imageView, matrix);
            return;
        }
        if (matrix == null) {
            Drawable drawable = imageView.getDrawable();
            if (drawable != null) {
                drawable.setBounds(0, 0, (imageView.getWidth() - imageView.getPaddingLeft()) - imageView.getPaddingRight(), (imageView.getHeight() - imageView.getPaddingTop()) - imageView.getPaddingBottom());
                imageView.invalidate();
                return;
            }
            return;
        }
        if (c) {
            try {
                ua.a(imageView, matrix);
            } catch (NoSuchMethodError unused) {
                c = false;
            }
        }
    }

    public static int c(Comparable comparable, Comparable comparable2) {
        if (comparable == null) {
            return comparable2 == null ? 0 : -1;
        }
        if (comparable2 == null) {
            return 1;
        }
        return comparable.compareTo(comparable2);
    }

    public static final NavOptions d(Function1 function1) {
        e41 e41Var = new e41();
        function1.invoke(e41Var);
        d41 d41Var = e41Var.a;
        d41Var.a = false;
        d41Var.b = false;
        int i = e41Var.b;
        boolean z = e41Var.c;
        d41Var.c = i;
        d41Var.d = false;
        d41Var.e = z;
        return d41Var.a();
    }

    /* JADX WARN: Code duplicated, block: B:40:0x00bd  */
    /* JADX WARN: Code duplicated, block: B:61:0x0110 A[PHI: r0
  0x0110: PHI (r0v24 kotlinx.serialization.KSerializer) = (r0v2 kotlinx.serialization.KSerializer), (r0v13 kotlinx.serialization.KSerializer) binds: [B:60:0x010e, B:98:0x019c] A[DONT_GENERATE, DONT_INLINE]] */
    public static final KSerializer g(KClass kClass) throws IllegalAccessException, InvocationTargetException {
        Object obj;
        KSerializer kSerializerE;
        Field field;
        Object obj2;
        Field field2;
        KSerializer h60Var;
        at1 at1Var;
        KClass kClass2;
        kClass.getClass();
        Class clsJ = d72.j(kClass);
        KSerializer[] kSerializerArr = (KSerializer[]) Arrays.copyOf(new KSerializer[0], 0);
        if (clsJ.isEnum() && clsJ.getAnnotation(at1.class) == null && clsJ.getAnnotation(pb1.class) == null) {
            Object[] enumConstants = clsJ.getEnumConstants();
            String canonicalName = clsJ.getCanonicalName();
            canonicalName.getClass();
            enumConstants.getClass();
            h60Var = new h60(canonicalName, (Enum[]) enumConstants);
        } else {
            KSerializer[] kSerializerArr2 = (KSerializer[]) Arrays.copyOf(kSerializerArr, kSerializerArr.length);
            rb1 rb1Var = null;
            try {
                Field declaredField = clsJ.getDeclaredField("Companion");
                declaredField.setAccessible(true);
                obj = declaredField.get(null);
            } catch (Throwable unused) {
                obj = null;
            }
            KSerializer kSerializerE2 = obj == null ? null : nr2.e(obj, (KSerializer[]) Arrays.copyOf(kSerializerArr2, kSerializerArr2.length));
            if (kSerializerE2 != null) {
                h60Var = kSerializerE2;
            } else {
                String canonicalName2 = clsJ.getCanonicalName();
                if (canonicalName2 == null || canonicalName2.startsWith("java.") || canonicalName2.startsWith("kotlin.")) {
                    kSerializerE = null;
                } else {
                    Field[] declaredFields = clsJ.getDeclaredFields();
                    declaredFields.getClass();
                    int length = declaredFields.length;
                    int i = 0;
                    boolean z = false;
                    Field field3 = null;
                    while (true) {
                        if (i >= length) {
                            if (!z) {
                                break;
                            }
                            break;
                        }
                        Field field4 = declaredFields[i];
                        if (im0.c(field4.getName(), "INSTANCE") && im0.c(field4.getType(), clsJ) && Modifier.isStatic(field4.getModifiers())) {
                            if (!z) {
                                z = true;
                                field3 = field4;
                            }
                        }
                        i++;
                        field3 = null;
                        break;
                    }
                    if (field3 == null) {
                        kSerializerE = null;
                    } else {
                        Object obj3 = field3.get(null);
                        Method[] methods = clsJ.getMethods();
                        methods.getClass();
                        int length2 = methods.length;
                        int i2 = 0;
                        boolean z2 = false;
                        Method method = null;
                        while (true) {
                            if (i2 >= length2) {
                                if (!z2) {
                                    break;
                                }
                                break;
                            }
                            Method method2 = methods[i2];
                            if (im0.c(method2.getName(), "serializer")) {
                                Class<?>[] parameterTypes = method2.getParameterTypes();
                                parameterTypes.getClass();
                                if (parameterTypes.length == 0 && im0.c(method2.getReturnType(), KSerializer.class)) {
                                    if (!z2) {
                                        z2 = true;
                                        method = method2;
                                    }
                                }
                            }
                            i2++;
                            method = null;
                            break;
                        }
                        if (method == null) {
                            kSerializerE = null;
                        } else {
                            Object objInvoke = method.invoke(obj3, null);
                            if (objInvoke instanceof KSerializer) {
                                kSerializerE = (KSerializer) objInvoke;
                            } else {
                                kSerializerE = null;
                            }
                        }
                    }
                }
                if (kSerializerE != null) {
                    h60Var = kSerializerE;
                } else {
                    KSerializer[] kSerializerArr3 = (KSerializer[]) Arrays.copyOf(kSerializerArr, kSerializerArr.length);
                    Field[] declaredFields2 = clsJ.getDeclaredFields();
                    declaredFields2.getClass();
                    int length3 = declaredFields2.length;
                    int i3 = 0;
                    while (true) {
                        if (i3 >= length3) {
                            field = null;
                            break;
                        }
                        field = declaredFields2[i3];
                        if (Modifier.isStatic(field.getModifiers()) && field.getType().getAnnotation(n21.class) != null) {
                            break;
                        }
                        i3++;
                    }
                    if (field == null) {
                        obj2 = null;
                    } else {
                        try {
                            field.setAccessible(true);
                            obj2 = field.get(null);
                        } catch (Throwable unused2) {
                            obj2 = null;
                        }
                    }
                    if (obj2 == null || (kSerializerE = nr2.e(obj2, (KSerializer[]) Arrays.copyOf(kSerializerArr3, kSerializerArr3.length))) == null) {
                        try {
                            Class<?>[] declaredClasses = clsJ.getDeclaredClasses();
                            declaredClasses.getClass();
                            int length4 = declaredClasses.length;
                            Class<?> cls = null;
                            int i4 = 0;
                            boolean z3 = false;
                            while (true) {
                                if (i4 < length4) {
                                    Class<?> cls2 = declaredClasses[i4];
                                    if (cls2.getSimpleName().equals("$serializer")) {
                                        if (!z3) {
                                            z3 = true;
                                            cls = cls2;
                                        }
                                    }
                                    i4++;
                                } else if (!z3) {
                                }
                                cls = null;
                                break;
                            }
                            Object obj4 = (cls == null || (field2 = cls.getField("INSTANCE")) == null) ? null : field2.get(null);
                            kSerializerE = obj4 instanceof KSerializer ? (KSerializer) obj4 : null;
                        } catch (NoSuchFieldException unused3) {
                        }
                    }
                    if (kSerializerE != null) {
                        h60Var = kSerializerE;
                    } else {
                        if (clsJ.getAnnotation(pb1.class) != null || ((at1Var = (at1) clsJ.getAnnotation(at1.class)) != null && pj1.a(at1Var.with()).equals(pj1.a(rb1.class)))) {
                            rb1Var = new rb1(pj1.a(clsJ));
                        }
                        h60Var = rb1Var;
                    }
                }
            }
        }
        if (h60Var == null) {
            kClass2 = kClass;
            h60Var = (KSerializer) td1.a.get(kClass2);
        } else {
            kClass2 = kClass;
        }
        if (h60Var != null) {
            return h60Var;
        }
        String simpleName = kClass2.getSimpleName();
        if (simpleName == null) {
            simpleName = "<local class name not available>";
        }
        throw new ql0(b2.q("Serializer for class '", simpleName, "' is not found.\nPlease ensure that class is marked as '@Serializable' and that the serialization compiler plugin is applied.\n"));
    }

    public static final String h(int i, long j) {
        if (j >= 0) {
            px2.e(i);
            String string = Long.toString(j, i);
            string.getClass();
            return string;
        }
        long j2 = i;
        long j3 = ((j >>> 1) / j2) << 1;
        long j4 = j - (j3 * j2);
        if (j4 >= j2) {
            j4 -= j2;
            j3++;
        }
        px2.e(i);
        String string2 = Long.toString(j3, i);
        string2.getClass();
        px2.e(i);
        String string3 = Long.toString(j4, i);
        string3.getClass();
        return string2.concat(string3);
    }

    public static String i(String str, Object... objArr) {
        int length;
        int length2;
        int iIndexOf;
        String string;
        int i = 0;
        int i2 = 0;
        while (true) {
            length = objArr.length;
            if (i2 >= length) {
                break;
            }
            Object obj = objArr[i2];
            if (obj == null) {
                string = "null";
            } else {
                try {
                    string = obj.toString();
                } catch (Exception e) {
                    String strQ = b2.q(obj.getClass().getName(), "@", Integer.toHexString(System.identityHashCode(obj)));
                    Logger.getLogger("com.google.common.base.Strings").logp(Level.WARNING, "com.google.common.base.Strings", "lenientToString", "Exception during lenientFormat for ".concat(strQ), (Throwable) e);
                    string = "<" + strQ + " threw " + e.getClass().getName() + ">";
                }
            }
            objArr[i2] = string;
            i2++;
        }
        StringBuilder sb = new StringBuilder(str.length() + (length * 16));
        int i3 = 0;
        while (true) {
            length2 = objArr.length;
            if (i >= length2 || (iIndexOf = str.indexOf("%s", i3)) == -1) {
                break;
            }
            sb.append((CharSequence) str, i3, iIndexOf);
            sb.append(objArr[i]);
            i++;
            i3 = iIndexOf + 2;
        }
        sb.append((CharSequence) str, i3, str.length());
        if (i < length2) {
            sb.append(" [");
            sb.append(objArr[i]);
            for (int i4 = i + 1; i4 < objArr.length; i4++) {
                sb.append(", ");
                sb.append(objArr[i4]);
            }
            sb.append(']');
        }
        return sb.toString();
    }

    public static c33 j(Context context, String str) {
        String strConcat;
        String str2;
        if (TextUtils.isEmpty(str)) {
            return null;
        }
        String[] strArrSplit = str.split("/", -1);
        int length = strArrSplit.length;
        if (length == 1) {
            String strValueOf = String.valueOf(context.getPackageName());
            str2 = strArrSplit[0];
            strConcat = strValueOf.concat("_preferences");
        } else {
            if (length != 2) {
                return null;
            }
            strConcat = strArrSplit[0];
            str2 = strArrSplit[1];
        }
        if (TextUtils.isEmpty(strConcat) || TextUtils.isEmpty(str2)) {
            return null;
        }
        return new c33(strConcat, str2);
    }

    public static Object k(Context context, String str, lj3 lj3Var) throws bk3 {
        try {
            try {
                return lj3Var.zza(e20.c(context, e20.PREFER_REMOTE, "com.google.android.gms.ads.dynamite").b(str));
            } catch (Exception e) {
                throw new bk3(e);
            }
        } catch (Exception e2) {
            throw new bk3(e2);
        }
    }

    public static n93 l() {
        ClassLoader classLoader = ia3.class.getClassLoader();
        if (n93.class.equals(n93.class)) {
            try {
                try {
                    if (Class.forName("com.google.protobuf.BlazeGeneratedExtensionRegistryLiteLoader", true, classLoader).getConstructor(null).newInstance(null) == null) {
                        throw null;
                    }
                    throw new ClassCastException();
                } catch (ReflectiveOperationException e) {
                    throw new IllegalStateException(e);
                }
            } catch (ClassNotFoundException unused) {
            }
        }
        try {
            Iterator it = Arrays.asList(new ia3[0]).iterator();
            ArrayList arrayList = new ArrayList();
            while (it.hasNext()) {
                try {
                    if (it.next() == null) {
                        throw null;
                    }
                    throw new ClassCastException();
                } catch (ServiceConfigurationError e2) {
                    Logger.getLogger(y83.class.getName()).logp(Level.SEVERE, "com.google.protobuf.GeneratedExtensionRegistryLoader", "load", "Unable to load ".concat(n93.class.getSimpleName()), (Throwable) e2);
                }
            }
            if (arrayList.size() == 1) {
                return (n93) arrayList.get(0);
            }
            if (arrayList.size() == 0) {
                return null;
            }
            try {
                return (n93) n93.class.getMethod("combine", Collection.class).invoke(null, arrayList);
            } catch (ReflectiveOperationException e3) {
                throw new IllegalStateException(e3);
            }
        } catch (Throwable th) {
            throw new ServiceConfigurationError(th.getMessage(), th);
        }
    }

    public static void m(Context context, HashSet hashSet) {
        HashMap map;
        f33 f33Var = new f33(context);
        Iterator it = hashSet.iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            map = f33Var.c;
            if (!zHasNext) {
                break;
            }
            String str = (String) it.next();
            c33 c33VarJ = j(context, str);
            if (c33VarJ == null) {
                Log.d("UserMessagingPlatform", "clearKeys: unable to process key: ".concat(String.valueOf(str)));
            } else {
                String str2 = c33VarJ.zza;
                if (!map.containsKey(str2)) {
                    map.put(str2, f33Var.b.getSharedPreferences(str2, 0).edit());
                }
                ((SharedPreferences.Editor) map.get(str2)).remove(c33VarJ.zzb);
            }
        }
        Iterator it2 = map.values().iterator();
        while (it2.hasNext()) {
            ((SharedPreferences.Editor) it2.next()).commit();
        }
    }

    public void f() {
    }

    public void e(FloatingActionButton floatingActionButton) {
    }
}
