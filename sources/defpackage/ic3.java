package defpackage;

import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ic3 {
    public static final char[] a;

    static {
        char[] cArr = new char[80];
        a = cArr;
        Arrays.fill(cArr, ' ');
    }

    public static void a(StringBuilder sb, int i, String str, Object obj) {
        if (obj instanceof List) {
            Iterator it = ((List) obj).iterator();
            while (it.hasNext()) {
                a(sb, i, str, it.next());
            }
            return;
        }
        if (obj instanceof Map) {
            Iterator it2 = ((Map) obj).entrySet().iterator();
            while (it2.hasNext()) {
                a(sb, i, str, (Map.Entry) it2.next());
            }
            return;
        }
        sb.append('\n');
        b(sb, i);
        if (!str.isEmpty()) {
            StringBuilder sb2 = new StringBuilder();
            sb2.append(Character.toLowerCase(str.charAt(0)));
            for (int i2 = 1; i2 < str.length(); i2++) {
                char cCharAt = str.charAt(i2);
                if (Character.isUpperCase(cCharAt)) {
                    sb2.append("_");
                }
                sb2.append(Character.toLowerCase(cCharAt));
            }
            str = sb2.toString();
        }
        sb.append(str);
        if (obj instanceof String) {
            sb.append(": \"");
            f83 f83Var = f83.zza;
            sb.append(uy1.n(new b83(((String) obj).getBytes(eb3.a))));
            sb.append('\"');
            return;
        }
        if (obj instanceof f83) {
            sb.append(": \"");
            sb.append(uy1.n((f83) obj));
            sb.append('\"');
            return;
        }
        if (obj instanceof ra3) {
            sb.append(" {");
            c((ra3) obj, sb, i + 2);
            sb.append("\n");
            b(sb, i);
            sb.append("}");
            return;
        }
        if (!(obj instanceof Map.Entry)) {
            sb.append(": ");
            sb.append(obj);
            return;
        }
        int i3 = i + 2;
        sb.append(" {");
        Map.Entry entry = (Map.Entry) obj;
        a(sb, i3, "key", entry.getKey());
        a(sb, i3, AppMeasurementSdk.ConditionalUserProperty.VALUE, entry.getValue());
        sb.append("\n");
        b(sb, i);
        sb.append("}");
    }

    public static void b(StringBuilder sb, int i) {
        while (i > 0) {
            int i2 = 80;
            if (i <= 80) {
                i2 = i;
            }
            sb.append(a, 0, i2);
            i -= i2;
        }
    }

    /* JADX WARN: Code duplicated, block: B:103:0x0200  */
    public static void c(ra3 ra3Var, StringBuilder sb, int i) {
        int i2;
        int i3;
        boolean zEquals;
        Method method;
        Method method2;
        HashSet hashSet = new HashSet();
        HashMap map = new HashMap();
        TreeMap treeMap = new TreeMap();
        Method[] declaredMethods = ra3Var.getClass().getDeclaredMethods();
        int length = declaredMethods.length;
        int i4 = 0;
        while (true) {
            i2 = 3;
            if (i4 >= length) {
                break;
            }
            Method method3 = declaredMethods[i4];
            if (!Modifier.isStatic(method3.getModifiers()) && method3.getName().length() >= 3) {
                if (method3.getName().startsWith("set")) {
                    hashSet.add(method3.getName());
                } else if (Modifier.isPublic(method3.getModifiers()) && method3.getParameterTypes().length == 0) {
                    if (method3.getName().startsWith("has")) {
                        map.put(method3.getName(), method3);
                    } else if (method3.getName().startsWith("get")) {
                        treeMap.put(method3.getName(), method3);
                    }
                }
            }
            i4++;
        }
        for (Map.Entry entry : treeMap.entrySet()) {
            String strSubstring = ((String) entry.getKey()).substring(i2);
            if (!strSubstring.endsWith("List") || strSubstring.endsWith("OrBuilderList") || strSubstring.equals("List") || (method2 = (Method) entry.getValue()) == null) {
                i3 = i2;
            } else {
                i3 = i2;
                if (method2.getReturnType().equals(List.class)) {
                    a(sb, i, strSubstring.substring(0, strSubstring.length() - 4), ra3.m(method2, ra3Var, new Object[0]));
                }
                i2 = i3;
            }
            if (strSubstring.endsWith("Map") && !strSubstring.equals("Map") && (method = (Method) entry.getValue()) != null && method.getReturnType().equals(Map.class) && !method.isAnnotationPresent(Deprecated.class) && Modifier.isPublic(method.getModifiers())) {
                a(sb, i, strSubstring.substring(0, strSubstring.length() - 3), ra3.m(method, ra3Var, new Object[0]));
            } else if (hashSet.contains("set".concat(strSubstring)) && (!strSubstring.endsWith("Bytes") || !treeMap.containsKey("get".concat(strSubstring.substring(0, strSubstring.length() - 5))))) {
                Method method4 = (Method) entry.getValue();
                Method method5 = (Method) map.get("has".concat(strSubstring));
                if (method4 != null) {
                    Object objM = ra3.m(method4, ra3Var, new Object[0]);
                    if (method5 == null) {
                        if (objM instanceof Boolean) {
                            if (((Boolean) objM).booleanValue()) {
                                a(sb, i, strSubstring, objM);
                            }
                        } else if (objM instanceof Integer) {
                            if (((Integer) objM).intValue() != 0) {
                                a(sb, i, strSubstring, objM);
                            }
                        } else if (objM instanceof Float) {
                            if (Float.floatToRawIntBits(((Float) objM).floatValue()) != 0) {
                                a(sb, i, strSubstring, objM);
                            }
                        } else if (!(objM instanceof Double)) {
                            if (objM instanceof String) {
                                zEquals = objM.equals("");
                            } else if (objM instanceof f83) {
                                zEquals = objM.equals(f83.zza);
                            } else if (objM instanceof w53) {
                                if (objM != ((ra3) ((ra3) ((w53) objM)).h(6))) {
                                    a(sb, i, strSubstring, objM);
                                }
                            } else if (!(objM instanceof Enum) || ((Enum) objM).ordinal() != 0) {
                                a(sb, i, strSubstring, objM);
                            }
                            if (!zEquals) {
                                a(sb, i, strSubstring, objM);
                            }
                        } else if (Double.doubleToRawLongBits(((Double) objM).doubleValue()) != 0) {
                            a(sb, i, strSubstring, objM);
                        }
                    } else if (((Boolean) ra3.m(method5, ra3Var, new Object[0])).booleanValue()) {
                        a(sb, i, strSubstring, objM);
                    }
                }
            }
            i2 = i3;
        }
        jd3 jd3Var = ra3Var.zzc;
        if (jd3Var != null) {
            for (int i5 = 0; i5 < jd3Var.a; i5++) {
                a(sb, i, String.valueOf(jd3Var.b[i5] >>> 3), jd3Var.c[i5]);
            }
        }
    }
}
