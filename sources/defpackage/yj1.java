package defpackage;

import android.util.Log;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yj1 {
    public static final yj1 INSTANCE = new yj1();

    public static boolean a(Class cls, Class cls2) {
        Method[] methods = cls2.getMethods();
        methods.getClass();
        for (Method method : methods) {
            if (!b(cls.getName() + '#' + method.getName() + " is not valid", new s2(cls, method, (byte) 2))) {
                return false;
            }
        }
        return true;
    }

    public static final boolean b(String str, Function0 function0) {
        function0.getClass();
        try {
            boolean zBooleanValue = ((Boolean) function0.invoke()).booleanValue();
            if (!zBooleanValue) {
                Log.e("ReflectionGuard", str);
            }
            return zBooleanValue;
        } catch (ClassNotFoundException unused) {
            Log.e("ReflectionGuard", "ClassNotFound: ".concat(str));
            return false;
        } catch (NoSuchFieldException unused2) {
            Log.e("ReflectionGuard", "NoSuchField: ".concat(str));
            return false;
        } catch (NoSuchMethodException unused3) {
            Log.e("ReflectionGuard", "NoSuchMethod: ".concat(str));
            return false;
        }
    }
}
