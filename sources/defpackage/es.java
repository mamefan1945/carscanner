package defpackage;

import com.google.gson.InstanceCreator;
import com.google.gson.JsonIOException;
import com.google.gson.ReflectionAccessFilter;
import com.google.gson.reflect.TypeToken;
import java.lang.reflect.Constructor;
import java.lang.reflect.Modifier;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.Type;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collection;
import java.util.EnumMap;
import java.util.EnumSet;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;
import java.util.TreeSet;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.ConcurrentSkipListMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class es {
    public final Map a;
    public final boolean b;
    public final List c;

    public es(Map map, boolean z, List list) {
        this.a = map;
        this.b = z;
        this.c = list;
    }

    public static String a(Class cls) {
        int modifiers = cls.getModifiers();
        if (Modifier.isInterface(modifiers)) {
            return "Interfaces can't be instantiated! Register an InstanceCreator or a TypeAdapter for this type. Interface name: ".concat(cls.getName());
        }
        if (!Modifier.isAbstract(modifiers)) {
            return null;
        }
        return "Abstract classes can't be instantiated! Adjust the R8 configuration or register an InstanceCreator or a TypeAdapter for this type. Class name: " + cls.getName() + "\nSee https://github.com/google/gson/blob/main/Troubleshooting.md#r8-abstract-class";
    }

    /* JADX WARN: Code duplicated, block: B:41:0x00ca  */
    /* JADX WARN: Code duplicated, block: B:71:0x014a  */
    /* JADX WARN: Code duplicated, block: B:73:0x0152  */
    /* JADX WARN: Code duplicated, block: B:74:0x0158  */
    /* JADX WARN: Code duplicated, block: B:76:0x0160  */
    /* JADX WARN: Code duplicated, block: B:77:0x0166  */
    /* JADX WARN: Code duplicated, block: B:79:0x016e  */
    /* JADX WARN: Code duplicated, block: B:80:0x0174  */
    /* JADX WARN: Code duplicated, block: B:82:0x017c  */
    public final i81 b(TypeToken typeToken, boolean z) {
        i81 i81Var;
        i81 o2Var;
        final String str;
        final Type type = typeToken.getType();
        Class rawType = typeToken.getRawType();
        Map map = this.a;
        final InstanceCreator instanceCreator = (InstanceCreator) map.get(type);
        final byte b = 0;
        if (instanceCreator != null) {
            return new i81(instanceCreator, type, b) { // from class: ds
                public final /* synthetic */ byte a;
                public final /* synthetic */ InstanceCreator b;

                {
                    this.a = b;
                }

                @Override // defpackage.i81
                public final Object g() {
                    byte b2 = this.a;
                    InstanceCreator instanceCreator2 = this.b;
                    switch (b2) {
                        case 0:
                            break;
                    }
                    return instanceCreator2.a();
                }
            };
        }
        final InstanceCreator instanceCreator2 = (InstanceCreator) map.get(rawType);
        final byte b2 = 1;
        if (instanceCreator2 != null) {
            return new i81(instanceCreator2, type, b2) { // from class: ds
                public final /* synthetic */ byte a;
                public final /* synthetic */ InstanceCreator b;

                {
                    this.a = b2;
                }

                @Override // defpackage.i81
                public final Object g() {
                    byte b3 = this.a;
                    InstanceCreator instanceCreator3 = this.b;
                    switch (b3) {
                        case 0:
                            break;
                    }
                    return instanceCreator3.a();
                }
            };
        }
        cs csVar = null;
        if (EnumSet.class.isAssignableFrom(rawType)) {
            i81Var = new i81() { // from class: bs
                @Override // defpackage.i81
                public final Object g() {
                    byte b3 = b;
                    Type type2 = type;
                    switch (b3) {
                        case 0:
                            if (!(type2 instanceof ParameterizedType)) {
                                pq.a(type2, "Invalid EnumSet type: ");
                                return null;
                            }
                            Type type3 = ((ParameterizedType) type2).getActualTypeArguments()[0];
                            if (type3 instanceof Class) {
                                return EnumSet.noneOf((Class) type3);
                            }
                            pq.a(type2, "Invalid EnumSet type: ");
                            return null;
                        default:
                            if (!(type2 instanceof ParameterizedType)) {
                                pq.a(type2, "Invalid EnumMap type: ");
                                return null;
                            }
                            Type type4 = ((ParameterizedType) type2).getActualTypeArguments()[0];
                            if (type4 instanceof Class) {
                                return new EnumMap((Class) type4);
                            }
                            pq.a(type2, "Invalid EnumMap type: ");
                            return null;
                    }
                }
            };
        } else {
            i81Var = rawType == EnumMap.class ? new i81() { // from class: bs
                @Override // defpackage.i81
                public final Object g() {
                    byte b3 = b2;
                    Type type2 = type;
                    switch (b3) {
                        case 0:
                            if (!(type2 instanceof ParameterizedType)) {
                                pq.a(type2, "Invalid EnumSet type: ");
                                return null;
                            }
                            Type type3 = ((ParameterizedType) type2).getActualTypeArguments()[0];
                            if (type3 instanceof Class) {
                                return EnumSet.noneOf((Class) type3);
                            }
                            pq.a(type2, "Invalid EnumSet type: ");
                            return null;
                        default:
                            if (!(type2 instanceof ParameterizedType)) {
                                pq.a(type2, "Invalid EnumMap type: ");
                                return null;
                            }
                            Type type4 = ((ParameterizedType) type2).getActualTypeArguments()[0];
                            if (type4 instanceof Class) {
                                return new EnumMap((Class) type4);
                            }
                            pq.a(type2, "Invalid EnumMap type: ");
                            return null;
                    }
                }
            } : null;
        }
        if (i81Var != null) {
            return i81Var;
        }
        ReflectionAccessFilter.FilterResult filterResultA = tj1.a(rawType, this.c);
        final byte b3 = 2;
        if (Modifier.isAbstract(rawType.getModifiers())) {
            o2Var = null;
        } else {
            try {
                Constructor declaredConstructor = rawType.getDeclaredConstructor(null);
                ReflectionAccessFilter.FilterResult filterResult = ReflectionAccessFilter.FilterResult.ALLOW;
                if (filterResultA != filterResult && (!sj1.INSTANCE.a(null, declaredConstructor) || (filterResultA == ReflectionAccessFilter.FilterResult.BLOCK_ALL && !Modifier.isPublic(declaredConstructor.getModifiers())))) {
                    final String str2 = "Unable to invoke no-args constructor of " + rawType + "; constructor is not accessible and ReflectionAccessFilter does not permit making it accessible. Register an InstanceCreator or a TypeAdapter for this type, change the visibility of the constructor or adjust the access filter.";
                    o2Var = new i81() { // from class: as
                        @Override // defpackage.i81
                        public final Object g() {
                            byte b4 = b2;
                            String str3 = str2;
                            switch (b4) {
                                case 0:
                                    throw new JsonIOException(str3);
                                case 1:
                                    throw new JsonIOException(str3);
                                case 2:
                                    throw new JsonIOException(str3);
                                case 3:
                                    throw new JsonIOException(str3);
                                case 4:
                                    throw new JsonIOException(str3);
                                default:
                                    throw new JsonIOException(str3);
                            }
                        }
                    };
                } else if (filterResultA == filterResult) {
                    gw gwVar = xj1.a;
                    try {
                        declaredConstructor.setAccessible(true);
                        str = null;
                    } catch (Exception e) {
                        str = "Failed making constructor '" + xj1.b(declaredConstructor) + "' accessible; either increase its visibility or write a custom InstanceCreator or TypeAdapter for its declaring type: " + e.getMessage() + xj1.e(e);
                    }
                    if (str != null) {
                        o2Var = new i81() { // from class: as
                            @Override // defpackage.i81
                            public final Object g() {
                                byte b4 = b3;
                                String str3 = str;
                                switch (b4) {
                                    case 0:
                                        throw new JsonIOException(str3);
                                    case 1:
                                        throw new JsonIOException(str3);
                                    case 2:
                                        throw new JsonIOException(str3);
                                    case 3:
                                        throw new JsonIOException(str3);
                                    case 4:
                                        throw new JsonIOException(str3);
                                    default:
                                        throw new JsonIOException(str3);
                                }
                            }
                        };
                    } else {
                        o2Var = new o2(declaredConstructor, (byte) 6);
                    }
                } else {
                    o2Var = new o2(declaredConstructor, (byte) 6);
                }
            } catch (NoSuchMethodException unused) {
                o2Var = null;
            }
        }
        if (o2Var != null) {
            return o2Var;
        }
        final byte b4 = 4;
        final byte b5 = 3;
        final byte b6 = 5;
        if (Collection.class.isAssignableFrom(rawType)) {
            if (rawType.isAssignableFrom(ArrayList.class)) {
                csVar = new cs((byte) 5);
            } else if (rawType.isAssignableFrom(LinkedHashSet.class)) {
                csVar = new cs((byte) 6);
            } else if (rawType.isAssignableFrom(TreeSet.class)) {
                csVar = new cs((byte) 7);
            } else if (rawType.isAssignableFrom(ArrayDeque.class)) {
                csVar = new cs((byte) 8);
            }
        } else if (Map.class.isAssignableFrom(rawType)) {
            if (rawType.isAssignableFrom(ms0.class)) {
                if (type instanceof ParameterizedType) {
                    Type[] actualTypeArguments = ((ParameterizedType) type).getActualTypeArguments();
                    if (actualTypeArguments.length == 0 || aj2.i(actualTypeArguments[0]) != String.class) {
                        if (rawType.isAssignableFrom(LinkedHashMap.class)) {
                            csVar = new cs((byte) 1);
                        } else if (rawType.isAssignableFrom(TreeMap.class)) {
                            csVar = new cs((byte) 2);
                        } else if (rawType.isAssignableFrom(ConcurrentHashMap.class)) {
                            csVar = new cs((byte) 3);
                        } else if (rawType.isAssignableFrom(ConcurrentSkipListMap.class)) {
                            csVar = new cs((byte) 4);
                        }
                    }
                }
                csVar = new cs((byte) 0);
            } else if (rawType.isAssignableFrom(LinkedHashMap.class)) {
                csVar = new cs((byte) 1);
            } else if (rawType.isAssignableFrom(TreeMap.class)) {
                csVar = new cs((byte) 2);
            } else if (rawType.isAssignableFrom(ConcurrentHashMap.class)) {
                csVar = new cs((byte) 3);
            } else if (rawType.isAssignableFrom(ConcurrentSkipListMap.class)) {
                csVar = new cs((byte) 4);
            }
        }
        if (csVar != null) {
            return csVar;
        }
        final String strA = a(rawType);
        if (strA != null) {
            return new i81() { // from class: as
                @Override // defpackage.i81
                public final Object g() {
                    byte b7 = b5;
                    String str3 = strA;
                    switch (b7) {
                        case 0:
                            throw new JsonIOException(str3);
                        case 1:
                            throw new JsonIOException(str3);
                        case 2:
                            throw new JsonIOException(str3);
                        case 3:
                            throw new JsonIOException(str3);
                        case 4:
                            throw new JsonIOException(str3);
                        default:
                            throw new JsonIOException(str3);
                    }
                }
            };
        }
        if (!z) {
            final String str3 = "Unable to create instance of " + rawType + "; Register an InstanceCreator or a TypeAdapter for this type.";
            return new i81() { // from class: as
                @Override // defpackage.i81
                public final Object g() {
                    byte b7 = b4;
                    String str4 = str3;
                    switch (b7) {
                        case 0:
                            throw new JsonIOException(str4);
                        case 1:
                            throw new JsonIOException(str4);
                        case 2:
                            throw new JsonIOException(str4);
                        case 3:
                            throw new JsonIOException(str4);
                        case 4:
                            throw new JsonIOException(str4);
                        default:
                            throw new JsonIOException(str4);
                    }
                }
            };
        }
        if (filterResultA != ReflectionAccessFilter.FilterResult.ALLOW) {
            final String str4 = "Unable to create instance of " + rawType + "; ReflectionAccessFilter does not permit using reflection or Unsafe. Register an InstanceCreator or a TypeAdapter for this type or adjust the access filter to allow using reflection.";
            return new i81() { // from class: as
                @Override // defpackage.i81
                public final Object g() {
                    byte b7 = b6;
                    String str5 = str4;
                    switch (b7) {
                        case 0:
                            throw new JsonIOException(str5);
                        case 1:
                            throw new JsonIOException(str5);
                        case 2:
                            throw new JsonIOException(str5);
                        case 3:
                            throw new JsonIOException(str5);
                        case 4:
                            throw new JsonIOException(str5);
                        default:
                            throw new JsonIOException(str5);
                    }
                }
            };
        }
        if (this.b) {
            return new o2(rawType, (byte) 5);
        }
        final String strConcat = "Unable to create instance of " + rawType + "; usage of JDK Unsafe is disabled. Registering an InstanceCreator or a TypeAdapter for this type, adding a no-args constructor, or enabling usage of JDK Unsafe may fix this problem.";
        if (rawType.getDeclaredConstructors().length == 0) {
            strConcat = strConcat.concat(" Or adjust your R8 configuration to keep the no-args constructor of the class.");
        }
        return new i81() { // from class: as
            @Override // defpackage.i81
            public final Object g() {
                byte b7 = b;
                String str5 = strConcat;
                switch (b7) {
                    case 0:
                        throw new JsonIOException(str5);
                    case 1:
                        throw new JsonIOException(str5);
                    case 2:
                        throw new JsonIOException(str5);
                    case 3:
                        throw new JsonIOException(str5);
                    case 4:
                        throw new JsonIOException(str5);
                    default:
                        throw new JsonIOException(str5);
                }
            }
        };
    }

    public final String toString() {
        return this.a.toString();
    }
}
