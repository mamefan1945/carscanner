package defpackage;

import com.google.gson.JsonParseException;
import com.google.gson.stream.JsonReader;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.util.Arrays;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class dk1 extends ak1 {
    public static final HashMap e;
    public final Constructor b;
    public final Object[] c;
    public final HashMap d;

    static {
        HashMap map = new HashMap();
        map.put(Byte.TYPE, (byte) 0);
        map.put(Short.TYPE, (short) 0);
        map.put(Integer.TYPE, 0);
        map.put(Long.TYPE, 0L);
        map.put(Float.TYPE, Float.valueOf(qf.HUE_RED));
        map.put(Double.TYPE, Double.valueOf(0.0d));
        map.put(Character.TYPE, (char) 0);
        map.put(Boolean.TYPE, Boolean.FALSE);
        e = map;
    }

    public dk1(Class cls, ck1 ck1Var, boolean z) {
        super(ck1Var);
        this.d = new HashMap();
        gw gwVar = xj1.a;
        Constructor constructorE = gwVar.e(cls);
        this.b = constructorE;
        if (z) {
            ek1.b(null, constructorE);
        } else {
            xj1.f(constructorE);
        }
        String[] strArrG = gwVar.g(cls);
        for (int i = 0; i < strArrG.length; i++) {
            this.d.put(strArrG[i], Integer.valueOf(i));
        }
        Class<?>[] parameterTypes = this.b.getParameterTypes();
        this.c = new Object[parameterTypes.length];
        for (int i2 = 0; i2 < parameterTypes.length; i2++) {
            this.c[i2] = e.get(parameterTypes[i2]);
        }
    }

    @Override // defpackage.ak1
    public final Object a() {
        return (Object[]) this.c.clone();
    }

    @Override // defpackage.ak1
    public final Object b(Object obj) {
        Object[] objArr = (Object[]) obj;
        Constructor constructor = this.b;
        try {
            return constructor.newInstance(objArr);
        } catch (IllegalAccessException e2) {
            gw gwVar = xj1.a;
            oc1.g("Unexpected IllegalAccessException occurred (Gson 2.13.1). Certain ReflectionAccessFilter features require Java >= 9 to work correctly. If you are not using ReflectionAccessFilter, report this to the Gson maintainers.", e2);
            return null;
        } catch (IllegalArgumentException e3) {
            e = e3;
            throw new RuntimeException("Failed to invoke constructor '" + xj1.b(constructor) + "' with args " + Arrays.toString(objArr), e);
        } catch (InstantiationException e4) {
            e = e4;
            throw new RuntimeException("Failed to invoke constructor '" + xj1.b(constructor) + "' with args " + Arrays.toString(objArr), e);
        } catch (InvocationTargetException e5) {
            oc1.g("Failed to invoke constructor '" + xj1.b(constructor) + "' with args " + Arrays.toString(objArr), e5.getCause());
            return null;
        }
    }

    @Override // defpackage.ak1
    public final void c(Object obj, JsonReader jsonReader, zj1 zj1Var) {
        Object[] objArr = (Object[]) obj;
        String str = zj1Var.c;
        Integer num = (Integer) this.d.get(str);
        if (num == null) {
            my1.l("Could not find the index in the constructor '", xj1.b(this.b), "' for field with name '", str, "', unable to determine which argument in the constructor the field corresponds to. This is unexpected behavior, as we expect the RecordComponents to have the same names as the fields in the Java class, and that the order of the RecordComponents is the same as the order of the canonical constructor parameters.");
            return;
        }
        int iIntValue = num.intValue();
        Object obj2 = zj1Var.g.read(jsonReader);
        if (obj2 != null || !zj1Var.h) {
            objArr[iIntValue] = obj2;
        } else {
            StringBuilder sbV = b2.v("null is not allowed as value for record component '", str, "' of primitive type; at path ");
            sbV.append(jsonReader.getPath());
            throw new JsonParseException(sbV.toString());
        }
    }
}
