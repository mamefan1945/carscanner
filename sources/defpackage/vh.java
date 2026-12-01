package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcelable;
import android.util.ArrayMap;
import android.util.Log;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.core.app.Person;
import androidx.core.graphics.drawable.IconCompat;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.lang.reflect.Constructor;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.AbstractCollection;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collection;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class vh {
    public static final ArrayMap a;
    public static final ArrayMap b;

    static {
        ArrayMap arrayMap = new ArrayMap();
        arrayMap.put(Boolean.class, "bool");
        arrayMap.put(Byte.class, "byte");
        arrayMap.put(Short.class, "short");
        arrayMap.put(Integer.class, "int");
        arrayMap.put(Long.class, "long");
        arrayMap.put(Double.class, "double");
        arrayMap.put(Float.class, TypedValues.Custom.S_FLOAT);
        arrayMap.put(String.class, TypedValues.Custom.S_STRING);
        arrayMap.put(Parcelable.class, "parcelable");
        arrayMap.put(Map.class, "map");
        arrayMap.put(List.class, "list");
        arrayMap.put(IconCompat.class, "image");
        a = arrayMap;
        ArrayMap arrayMap2 = new ArrayMap();
        arrayMap2.put(0, "primitive");
        arrayMap2.put(1, "iInterface");
        arrayMap2.put(9, "iBinder");
        arrayMap2.put(2, "map");
        arrayMap2.put(3, "set");
        arrayMap2.put(4, "list");
        arrayMap2.put(5, "object");
        arrayMap2.put(6, "image");
        b = arrayMap2;
    }

    public static void a(Bundle bundle, AbstractCollection abstractCollection, th thVar) throws uh {
        ArrayList parcelableArrayList = bundle.getParcelableArrayList("tag_value");
        if (parcelableArrayList == null) {
            throw new uh("Bundle is missing the collection", thVar);
        }
        int size = parcelableArrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = parcelableArrayList.get(i);
            i++;
            abstractCollection.add(f((Bundle) ((Parcelable) obj), thVar));
        }
    }

    public static Object b(Bundle bundle, th thVar) throws uh {
        String string = bundle.getString("tag_value");
        if (string == null) {
            throw new uh(b2.q("Missing enum name [", string, "]"), thVar);
        }
        String string2 = bundle.getString("tag_class_name");
        if (string2 == null) {
            throw new uh(b2.q("Missing enum className [", string2, "]"), thVar);
        }
        try {
            return g(Class.forName(string2), "valueOf", thVar).invoke(null, string);
        } catch (ClassNotFoundException e) {
            throw new uh(b2.q("Enum class [", string2, "] not found"), thVar, e);
        } catch (IllegalArgumentException e2) {
            throw new uh("Enum value [" + string + "] does not exist in enum class [" + string2 + "]", thVar, e2);
        } catch (ReflectiveOperationException e3) {
            throw new uh(b2.q("Enum of class [", string2, "] missing valueOf method"), thVar, e3);
        }
    }

    public static Object c(Bundle bundle, th thVar) throws uh {
        IBinder binder = bundle.getBinder("tag_value");
        if (binder == null) {
            throw new uh("Bundle is missing the binder", thVar);
        }
        String string = bundle.getString("tag_class_name");
        if (string == null) {
            throw new uh("Bundle is missing IInterface class name", thVar);
        }
        try {
            Object objInvoke = g(Class.forName(string), "asInterface", thVar).invoke(null, binder);
            if (objInvoke != null) {
                return objInvoke;
            }
            throw new uh("Failed to get interface from binder", thVar);
        } catch (ClassNotFoundException e) {
            throw new uh("Binder for unknown IInterface: ".concat(string), thVar, e);
        } catch (ReflectiveOperationException e2) {
            throw new uh("Method to create IInterface from a Binder is not accessible for interface: ".concat(string), thVar, e2);
        }
    }

    public static HashMap d(Bundle bundle, th thVar) throws uh {
        ArrayList parcelableArrayList = bundle.getParcelableArrayList("tag_value");
        if (parcelableArrayList == null) {
            throw new uh("Bundle is missing the map", thVar);
        }
        HashMap map = new HashMap();
        int size = parcelableArrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = parcelableArrayList.get(i);
            i++;
            Bundle bundle2 = (Bundle) ((Parcelable) obj);
            Bundle bundle3 = bundle2.getBundle("tag_1");
            Bundle bundle4 = bundle2.getBundle("tag_2");
            if (bundle3 == null) {
                throw new uh("Bundle is missing key", thVar);
            }
            map.put(f(bundle3, thVar), bundle4 == null ? null : f(bundle4, thVar));
        }
        return map;
    }

    public static Object e(Bundle bundle, th thVar) throws uh {
        String string = bundle.getString("tag_class_name");
        if (string == null) {
            throw new uh("Bundle is missing the class name", thVar);
        }
        try {
            Class<?> cls = Class.forName(string);
            if (!cls.isAnnotationPresent(yj.class)) {
                throw new uh("Invalid class not marked as CarProtocol: ".concat(string), thVar);
            }
            Constructor<?> declaredConstructor = cls.getDeclaredConstructor(null);
            declaredConstructor.setAccessible(true);
            Object objNewInstance = declaredConstructor.newInstance(null);
            ArrayList arrayListH = h(cls);
            int size = arrayListH.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayListH.get(i);
                i++;
                Field field = (Field) obj;
                field.setAccessible(true);
                String str = field.getDeclaringClass().getName() + field.getName();
                Object obj2 = bundle.get(str);
                if (obj2 == null) {
                    obj2 = bundle.get(str.replaceAll("androidx.core.graphics.drawable.IconCompat", "android.support.v4.graphics.drawable.IconCompat"));
                }
                if (obj2 instanceof Bundle) {
                    field.set(objNewInstance, f((Bundle) obj2, thVar));
                } else if (obj2 == null && Log.isLoggable("CarApp.Bun", 3)) {
                    Log.d("CarApp.Bun", "Value is null for field: " + field);
                }
            }
            return objNewInstance;
        } catch (ClassNotFoundException e) {
            throw new uh("Object for unknown class: ".concat(string), thVar, e);
        } catch (IllegalArgumentException e2) {
            throw new uh("Failed to deserialize class: ".concat(string), thVar, e2);
        } catch (NoSuchMethodException e3) {
            throw new uh("Object missing no args constructor: ".concat(string), thVar, e3);
        } catch (ReflectiveOperationException e4) {
            throw new uh("Constructor or field is not accessible: ".concat(string), thVar, e4);
        }
    }

    public static Object f(Bundle bundle, th thVar) {
        ClassLoader classLoader = vh.class.getClassLoader();
        Objects.requireNonNull(classLoader);
        bundle.setClassLoader(classLoader);
        int i = bundle.getInt("tag_class_type");
        String str = (String) b.get(Integer.valueOf(bundle.getInt("tag_class_type")));
        if (str == null) {
            str = "unknown";
        }
        th thVar2 = new th(bundle, str, thVar.b);
        try {
            switch (i) {
                case 0:
                    Object obj = bundle.get("tag_value");
                    if (obj == null) {
                        throw new uh("Bundle is missing the primitive value", thVar2);
                    }
                    thVar2.close();
                    return obj;
                case 1:
                    Object objC = c(bundle, thVar2);
                    thVar2.close();
                    return objC;
                case 2:
                    HashMap mapD = d(bundle, thVar2);
                    thVar2.close();
                    return mapD;
                case 3:
                    HashSet hashSet = new HashSet();
                    a(bundle, hashSet, thVar2);
                    thVar2.close();
                    return hashSet;
                case 4:
                    ArrayList arrayList = new ArrayList();
                    a(bundle, arrayList, thVar2);
                    thVar2.close();
                    return arrayList;
                case 5:
                    Object objE = e(bundle, thVar2);
                    thVar2.close();
                    return objE;
                case 6:
                    Bundle bundle2 = bundle.getBundle("tag_value");
                    if (bundle2 == null) {
                        throw new uh("IconCompat bundle is null", thVar2);
                    }
                    IconCompat iconCompatCreateFromBundle = IconCompat.createFromBundle(bundle2);
                    if (iconCompatCreateFromBundle == null) {
                        throw new uh("Failed to create IconCompat from bundle", thVar2);
                    }
                    thVar2.close();
                    return iconCompatCreateFromBundle;
                case 7:
                    Object objB = b(bundle, thVar2);
                    thVar2.close();
                    return objB;
                case 8:
                    String string = bundle.getString("tag_value");
                    if (string == null) {
                        throw new uh("Class is missing the class name", thVar2);
                    }
                    try {
                        Class<?> cls = Class.forName(string);
                        thVar2.close();
                        return cls;
                    } catch (ClassNotFoundException e) {
                        throw new uh("Class name is unknown: ".concat(string), thVar2, e);
                    }
                case 9:
                    IBinder binder = bundle.getBinder("tag_value");
                    if (binder == null) {
                        throw new uh("Bundle is missing the binder", thVar2);
                    }
                    thVar2.close();
                    return binder;
                case 10:
                    Person personFromBundle = Person.fromBundle(bundle);
                    thVar2.close();
                    return personFromBundle;
                default:
                    throw new uh("Unsupported class type in bundle: " + i, thVar2);
            }
        } catch (Throwable th) {
            thVar2.close();
            throw th;
        }
        try {
            thVar2.close();
        } catch (Throwable th2) {
            th.addSuppressed(th2);
        }
        throw th;
    }

    public static Method g(Class cls, String str, th thVar) throws uh {
        if (cls == null || cls == Object.class) {
            throw new uh("No method " + str + " in class " + cls, thVar);
        }
        for (Method method : cls.getDeclaredMethods()) {
            if (method.getName().equals(str)) {
                method.setAccessible(true);
                return method;
            }
        }
        return g(cls.getSuperclass(), str, thVar);
    }

    public static ArrayList h(Class cls) {
        ArrayList arrayList = new ArrayList();
        if (cls != null && cls != Object.class) {
            for (Field field : cls.getDeclaredFields()) {
                if (!Modifier.isStatic(field.getModifiers())) {
                    arrayList.add(field);
                }
            }
            arrayList.addAll(h(cls.getSuperclass()));
        }
        return arrayList;
    }

    public static String i(Class cls) {
        String str = (String) a.get(cls);
        if (str == null) {
            if (List.class.isAssignableFrom(cls)) {
                return "<List>";
            }
            if (Map.class.isAssignableFrom(cls)) {
                return "<Map>";
            }
            if (Set.class.isAssignableFrom(cls)) {
                return "<Set>";
            }
        }
        return str == null ? cls.getSimpleName() : str;
    }

    public static Bundle j(Collection collection, th thVar) {
        Bundle bundle = new Bundle(2);
        ArrayList<? extends Parcelable> arrayList = new ArrayList<>();
        Iterator it = collection.iterator();
        int i = 0;
        while (it.hasNext()) {
            arrayList.add(o(it.next(), "<item " + i + ">", thVar));
            i++;
        }
        bundle.putParcelableArrayList("tag_value", arrayList);
        return bundle;
    }

    public static Bundle k(Object obj, th thVar) throws uh {
        Bundle bundle = new Bundle(3);
        bundle.putInt("tag_class_type", 7);
        try {
            bundle.putString("tag_value", (String) g(obj.getClass(), AppMeasurementSdk.ConditionalUserProperty.NAME, thVar).invoke(obj, null));
            bundle.putString("tag_class_name", obj.getClass().getName());
            return bundle;
        } catch (ReflectiveOperationException e) {
            throw new uh("Enum missing name method", thVar, e);
        }
    }

    public static Bundle l(Map map, th thVar) {
        Bundle bundle = new Bundle(2);
        ArrayList<? extends Parcelable> arrayList = new ArrayList<>();
        int i = 0;
        for (Map.Entry entry : map.entrySet()) {
            Bundle bundle2 = new Bundle(2);
            bundle2.putBundle("tag_1", o(entry.getKey(), "<key " + i + ">", thVar));
            if (entry.getValue() != null) {
                bundle2.putBundle("tag_2", o(entry.getValue(), "<value " + i + ">", thVar));
            }
            i++;
            arrayList.add(bundle2);
        }
        bundle.putInt("tag_class_type", 2);
        bundle.putParcelableArrayList("tag_value", arrayList);
        return bundle;
    }

    public static Bundle m(Object obj, th thVar) throws uh {
        String name = obj.getClass().getName();
        if (!obj.getClass().isAnnotationPresent(yj.class)) {
            throw new uh("Invalid class not marked as CarProtocol: ".concat(name), thVar);
        }
        try {
            obj.getClass().getDeclaredConstructor(null);
            ArrayList arrayListH = h(obj.getClass());
            Bundle bundle = new Bundle(arrayListH.size() + 2);
            bundle.putInt("tag_class_type", 5);
            bundle.putString("tag_class_name", name);
            int size = arrayListH.size();
            int i = 0;
            while (i < size) {
                Object obj2 = arrayListH.get(i);
                i++;
                Field field = (Field) obj2;
                field.setAccessible(true);
                String strP = b2.p(field.getDeclaringClass().getName(), field.getName());
                try {
                    Object obj3 = field.get(obj);
                    if (obj3 != null) {
                        bundle.putParcelable(strP, o(obj3, field.getName(), thVar));
                    }
                } catch (IllegalAccessException e) {
                    throw new uh("Field is not accessible: ".concat(strP), thVar, e);
                }
            }
            return bundle;
        } catch (NoSuchMethodException e2) {
            throw new uh("Class to deserialize is missing a no args constructor: ".concat(name), thVar, e2);
        }
    }

    public static Bundle n(Object obj, th thVar) throws uh {
        Bundle bundle = new Bundle(2);
        bundle.putInt("tag_class_type", 0);
        if (obj instanceof Boolean) {
            bundle.putBoolean("tag_value", ((Boolean) obj).booleanValue());
            return bundle;
        }
        if (obj instanceof Byte) {
            bundle.putByte("tag_value", ((Byte) obj).byteValue());
            return bundle;
        }
        if (obj instanceof Character) {
            bundle.putChar("tag_value", ((Character) obj).charValue());
            return bundle;
        }
        if (obj instanceof Short) {
            bundle.putShort("tag_value", ((Short) obj).shortValue());
            return bundle;
        }
        if (obj instanceof Integer) {
            bundle.putInt("tag_value", ((Integer) obj).intValue());
            return bundle;
        }
        if (obj instanceof Long) {
            bundle.putLong("tag_value", ((Long) obj).longValue());
            return bundle;
        }
        if (obj instanceof Double) {
            bundle.putDouble("tag_value", ((Double) obj).doubleValue());
            return bundle;
        }
        if (obj instanceof Float) {
            bundle.putFloat("tag_value", ((Float) obj).floatValue());
            return bundle;
        }
        if (obj instanceof String) {
            bundle.putString("tag_value", (String) obj);
            return bundle;
        }
        if (!(obj instanceof Parcelable)) {
            throw new uh("Unsupported primitive type: ".concat(obj.getClass().getName()), thVar);
        }
        bundle.putParcelable("tag_value", (Parcelable) obj);
        return bundle;
    }

    public static Bundle o(Object obj, String str, th thVar) throws rh {
        ArrayDeque arrayDeque = thVar.b;
        if (obj != null) {
            Iterator it = arrayDeque.iterator();
            while (it.hasNext()) {
                if (((sh) it.next()).a == obj) {
                    throw new rh("Found cycle while bundling type ".concat(obj.getClass().getSimpleName()), thVar);
                }
            }
        }
        th thVar2 = new th(obj, str, arrayDeque);
        try {
            if (obj == null) {
                throw new uh("Bundling of null object is not supported", thVar2);
            }
            if (obj instanceof IconCompat) {
                Bundle bundle = new Bundle(2);
                bundle.putInt("tag_class_type", 6);
                bundle.putBundle("tag_value", ((IconCompat) obj).toBundle());
                thVar2.close();
                return bundle;
            }
            if (!(obj instanceof Boolean) && !(obj instanceof Byte) && !(obj instanceof Character) && !(obj instanceof Short) && !(obj instanceof Integer) && !(obj instanceof Long) && !(obj instanceof Double) && !(obj instanceof Float) && !(obj instanceof String) && !(obj instanceof Parcelable)) {
                if (obj instanceof IInterface) {
                    IInterface iInterface = (IInterface) obj;
                    Bundle bundle2 = new Bundle(3);
                    String name = iInterface.getClass().getName();
                    bundle2.putInt("tag_class_type", 1);
                    bundle2.putBinder("tag_value", iInterface.asBinder());
                    bundle2.putString("tag_class_name", name);
                    thVar2.close();
                    return bundle2;
                }
                if (obj instanceof IBinder) {
                    Bundle bundle3 = new Bundle(2);
                    bundle3.putInt("tag_class_type", 9);
                    bundle3.putBinder("tag_value", (IBinder) obj);
                    thVar2.close();
                    return bundle3;
                }
                if (obj instanceof Map) {
                    Bundle bundleL = l((Map) obj, thVar2);
                    thVar2.close();
                    return bundleL;
                }
                if (obj instanceof List) {
                    Bundle bundleJ = j((List) obj, thVar2);
                    bundleJ.putInt("tag_class_type", 4);
                    thVar2.close();
                    return bundleJ;
                }
                if (obj instanceof Set) {
                    Bundle bundleJ2 = j((Set) obj, thVar2);
                    bundleJ2.putInt("tag_class_type", 3);
                    thVar2.close();
                    return bundleJ2;
                }
                if (obj.getClass().isEnum()) {
                    Bundle bundleK = k(obj, thVar2);
                    thVar2.close();
                    return bundleK;
                }
                if (obj instanceof Class) {
                    Bundle bundle4 = new Bundle(2);
                    bundle4.putInt("tag_class_type", 8);
                    bundle4.putString("tag_value", ((Class) obj).getName());
                    thVar2.close();
                    return bundle4;
                }
                if (obj.getClass().isArray()) {
                    throw new uh("Object serializing contains an array, use a list or a set instead", thVar2);
                }
                if (!(obj instanceof Person)) {
                    Bundle bundleM = m(obj, thVar2);
                    thVar2.close();
                    return bundleM;
                }
                Bundle bundle5 = ((Person) obj).toBundle();
                bundle5.putInt("tag_class_type", 10);
                thVar2.close();
                return bundle5;
            }
            Bundle bundleN = n(obj, thVar2);
            thVar2.close();
            return bundleN;
        } catch (Throwable th) {
            try {
                thVar2.close();
            } catch (Throwable th2) {
                th.addSuppressed(th2);
            }
            throw th;
        }
    }
}
