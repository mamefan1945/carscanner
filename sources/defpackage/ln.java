package defpackage;

import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;
import java.util.Map;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlin.reflect.KClass;
import kotlin.reflect.KVisibility;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ln implements KClass, jn {
    public static final kn Companion = new kn();
    public static final Map b;
    public final Class a;

    static {
        int i = 0;
        List listI = vo.i(Function0.class, Function1.class, Function2.class, hf0.class, if0.class, jf0.class, zg2.class, kf0.class, lf0.class, mf0.class, ue0.class, ve0.class, we0.class, xe0.class, ye0.class, ze0.class, af0.class, bf0.class, cf0.class, df0.class, ef0.class, ff0.class, gf0.class);
        ArrayList arrayList = new ArrayList(wo.z(listI, 10));
        for (Object obj : listI) {
            int i2 = i + 1;
            if (i < 0) {
                vo.q();
                throw null;
            }
            arrayList.add(new z91((Class) obj, Integer.valueOf(i)));
            i = i2;
        }
        b = wv0.D(arrayList);
    }

    public ln(Class cls) {
        cls.getClass();
        this.a = cls;
    }

    public static void b() {
        throw new vt();
    }

    @Override // defpackage.jn
    public final Class a() {
        return this.a;
    }

    @Override // kotlin.reflect.KClass
    public final boolean equals(Object obj) {
        return (obj instanceof ln) && d72.k(this).equals(d72.k((KClass) obj));
    }

    @Override // kotlin.reflect.KAnnotatedElement
    public final List getAnnotations() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final Collection getConstructors() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass, kotlin.reflect.KDeclarationContainer
    public final Collection getMembers() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final Collection getNestedClasses() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final Object getObjectInstance() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final String getQualifiedName() {
        String strA;
        Companion.getClass();
        Class cls = this.a;
        cls.getClass();
        String strConcat = null;
        if (cls.isAnonymousClass() || cls.isLocalClass()) {
            return null;
        }
        if (!cls.isArray()) {
            String strA2 = kn.a(cls.getName());
            return strA2 == null ? cls.getCanonicalName() : strA2;
        }
        Class<?> componentType = cls.getComponentType();
        if (componentType.isPrimitive() && (strA = kn.a(componentType.getName())) != null) {
            strConcat = strA.concat("Array");
        }
        return strConcat == null ? "kotlin.Array" : strConcat;
    }

    @Override // kotlin.reflect.KClass
    public final List getSealedSubclasses() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final String getSimpleName() {
        String strB;
        Companion.getClass();
        Class cls = this.a;
        cls.getClass();
        String strConcat = null;
        if (cls.isAnonymousClass()) {
            return null;
        }
        if (!cls.isLocalClass()) {
            if (!cls.isArray()) {
                String strB2 = kn.b(cls.getName());
                return strB2 == null ? cls.getSimpleName() : strB2;
            }
            Class<?> componentType = cls.getComponentType();
            if (componentType.isPrimitive() && (strB = kn.b(componentType.getName())) != null) {
                strConcat = strB.concat("Array");
            }
            return strConcat == null ? "Array" : strConcat;
        }
        String simpleName = cls.getSimpleName();
        Method enclosingMethod = cls.getEnclosingMethod();
        if (enclosingMethod != null) {
            return ty1.C(simpleName, enclosingMethod.getName() + '$', simpleName);
        }
        Constructor<?> enclosingConstructor = cls.getEnclosingConstructor();
        if (enclosingConstructor == null) {
            int iW = ty1.w(simpleName, '$', 0, 6);
            return iW == -1 ? simpleName : simpleName.substring(iW + 1, simpleName.length());
        }
        return ty1.C(simpleName, enclosingConstructor.getName() + '$', simpleName);
    }

    @Override // kotlin.reflect.KClass
    public final List getSupertypes() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final List getTypeParameters() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final KVisibility getVisibility() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final int hashCode() {
        return d72.k(this).hashCode();
    }

    @Override // kotlin.reflect.KClass
    public final boolean isAbstract() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isCompanion() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isData() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isFinal() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isFun() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isInner() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isInstance(Object obj) {
        Companion.getClass();
        Class clsK = this.a;
        clsK.getClass();
        Map map = b;
        map.getClass();
        Integer num = (Integer) map.get(clsK);
        if (num != null) {
            return d72.p(num.intValue(), obj);
        }
        if (clsK.isPrimitive()) {
            clsK = d72.k(pj1.a(clsK));
        }
        return clsK.isInstance(obj);
    }

    @Override // kotlin.reflect.KClass
    public final boolean isOpen() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isSealed() {
        b();
        throw null;
    }

    @Override // kotlin.reflect.KClass
    public final boolean isValue() {
        b();
        throw null;
    }

    public final String toString() {
        return this.a.toString() + " (Kotlin reflection is not available)";
    }
}
