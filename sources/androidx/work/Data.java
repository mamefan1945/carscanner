package androidx.work;

import defpackage.b2;
import defpackage.cs;
import defpackage.im0;
import defpackage.ln;
import defpackage.my1;
import defpackage.nb;
import defpackage.pj1;
import defpackage.qf;
import defpackage.uo;
import defpackage.v2;
import defpackage.y23;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.DataInputStream;
import java.io.DataOutputStream;
import java.io.IOException;
import java.io.ObjectInputStream;
import java.io.ObjectOutputStream;
import java.io.Serializable;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Objects;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Data {
    public static final Companion Companion = new Companion(0);
    public static final Data EMPTY = new Builder().build();
    public static final int MAX_DATA_BYTES = 10240;
    public final HashMap a;

    public Data(Data data) {
        data.getClass();
        this.a = new HashMap(data.a);
    }

    public static final Data fromByteArray(byte[] bArr) {
        return Companion.fromByteArray(bArr);
    }

    public static final byte[] toByteArrayInternalV0(Data data) {
        return Companion.toByteArrayInternalV0(data);
    }

    public static final byte[] toByteArrayInternalV1(Data data) {
        return Companion.toByteArrayInternalV1(data);
    }

    /* JADX WARN: Code duplicated, block: B:25:0x0059  */
    public final boolean equals(Object obj) {
        boolean zEquals;
        if (this != obj) {
            if (obj != null && Data.class.equals(obj.getClass())) {
                HashMap map = ((Data) obj).a;
                HashMap map2 = this.a;
                Set<String> setKeySet = map2.keySet();
                if (im0.c(setKeySet, map.keySet())) {
                    for (String str : setKeySet) {
                        Object obj2 = map2.get(str);
                        Object obj3 = map.get(str);
                        if (obj2 == null || obj3 == null) {
                            zEquals = obj2 == obj3;
                        } else if (obj2 instanceof Object[]) {
                            Object[] objArr = (Object[]) obj2;
                            if (obj3 instanceof Object[]) {
                                zEquals = nb.x(objArr, (Object[]) obj3);
                            } else {
                                zEquals = obj2.equals(obj3);
                            }
                        } else {
                            zEquals = obj2.equals(obj3);
                        }
                        if (!zEquals) {
                        }
                    }
                }
            }
            return false;
        }
        return true;
    }

    public final boolean getBoolean(String str, boolean z) {
        str.getClass();
        Object objValueOf = Boolean.valueOf(z);
        Object obj = this.a.get(str);
        if (obj instanceof Boolean) {
            objValueOf = obj;
        }
        return ((Boolean) objValueOf).booleanValue();
    }

    public final boolean[] getBooleanArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        boolean[] zArr = new boolean[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Boolean");
                return null;
            }
            zArr[i] = ((Boolean) obj2).booleanValue();
        }
        return zArr;
    }

    public final byte getByte(String str, byte b) {
        str.getClass();
        Object objValueOf = Byte.valueOf(b);
        Object obj = this.a.get(str);
        if (obj instanceof Byte) {
            objValueOf = obj;
        }
        return ((Number) objValueOf).byteValue();
    }

    public final byte[] getByteArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        byte[] bArr = new byte[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Byte");
                return null;
            }
            bArr[i] = ((Byte) obj2).byteValue();
        }
        return bArr;
    }

    public final double getDouble(String str, double d) {
        str.getClass();
        Object objValueOf = Double.valueOf(d);
        Object obj = this.a.get(str);
        if (obj instanceof Double) {
            objValueOf = obj;
        }
        return ((Number) objValueOf).doubleValue();
    }

    public final double[] getDoubleArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        double[] dArr = new double[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Double");
                return null;
            }
            dArr[i] = ((Double) obj2).doubleValue();
        }
        return dArr;
    }

    public final float getFloat(String str, float f) {
        str.getClass();
        Object objValueOf = Float.valueOf(f);
        Object obj = this.a.get(str);
        if (obj instanceof Float) {
            objValueOf = obj;
        }
        return ((Number) objValueOf).floatValue();
    }

    public final float[] getFloatArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        float[] fArr = new float[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Float");
                return null;
            }
            fArr[i] = ((Float) obj2).floatValue();
        }
        return fArr;
    }

    public final int getInt(String str, int i) {
        str.getClass();
        Object objValueOf = Integer.valueOf(i);
        Object obj = this.a.get(str);
        if (obj instanceof Integer) {
            objValueOf = obj;
        }
        return ((Number) objValueOf).intValue();
    }

    public final int[] getIntArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        int[] iArr = new int[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Int");
                return null;
            }
            iArr[i] = ((Integer) obj2).intValue();
        }
        return iArr;
    }

    public final Map<String, Object> getKeyValueMap() {
        Map<String, Object> mapUnmodifiableMap = Collections.unmodifiableMap(this.a);
        mapUnmodifiableMap.getClass();
        return mapUnmodifiableMap;
    }

    public final long getLong(String str, long j) {
        str.getClass();
        Object objValueOf = Long.valueOf(j);
        Object obj = this.a.get(str);
        if (obj instanceof Long) {
            objValueOf = obj;
        }
        return ((Number) objValueOf).longValue();
    }

    public final long[] getLongArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        long[] jArr = new long[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.Long");
                return null;
            }
            jArr[i] = ((Long) obj2).longValue();
        }
        return jArr;
    }

    public final String getString(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (obj instanceof String) {
            return (String) obj;
        }
        return null;
    }

    public final String[] getStringArray(String str) {
        str.getClass();
        Object obj = this.a.get(str);
        if (!(obj instanceof Object[])) {
            return null;
        }
        Object[] objArr = (Object[]) obj;
        int length = objArr.length;
        String[] strArr = new String[length];
        for (int i = 0; i < length; i++) {
            Object obj2 = objArr[i];
            if (obj2 == null) {
                cs.h("null cannot be cast to non-null type kotlin.String");
                return null;
            }
            strArr[i] = (String) obj2;
        }
        return strArr;
    }

    public final <T> boolean hasKeyWithValueOfType(String str, Class<T> cls) {
        str.getClass();
        cls.getClass();
        Object obj = this.a.get(str);
        return obj != null && cls.isAssignableFrom(obj.getClass());
    }

    public final int hashCode() {
        int iHashCode = 0;
        for (Map.Entry entry : this.a.entrySet()) {
            Object value = entry.getValue();
            iHashCode += value instanceof Object[] ? Objects.hashCode(entry.getKey()) ^ Arrays.deepHashCode((Object[]) value) : entry.hashCode();
        }
        return iHashCode * 31;
    }

    public final int size() {
        return this.a.size();
    }

    public final byte[] toByteArray() {
        return Companion.toByteArrayInternalV1(this);
    }

    public final String toString() {
        return b2.s(new StringBuilder("Data {"), uo.L(this.a.entrySet(), null, null, null, new v2((byte) 5), 31), "}");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [java.io.Serializable, java.lang.Double[]] */
        /* JADX WARN: Type inference failed for: r0v2, types: [java.io.Serializable, java.lang.Float[]] */
        /* JADX WARN: Type inference failed for: r0v3, types: [java.io.Serializable, java.lang.Long[]] */
        /* JADX WARN: Type inference failed for: r0v4, types: [java.io.Serializable, java.lang.Integer[]] */
        /* JADX WARN: Type inference failed for: r0v5, types: [java.io.Serializable, java.lang.Byte[]] */
        /* JADX WARN: Type inference failed for: r0v6, types: [java.io.Serializable, java.lang.Boolean[]] */
        /* JADX WARN: Type inference failed for: r1v14, types: [java.io.Serializable, java.lang.String[]] */
        public static final Serializable a(DataInputStream dataInputStream, byte b) throws IOException {
            if (b == 0) {
                return null;
            }
            if (b == 1) {
                return Boolean.valueOf(dataInputStream.readBoolean());
            }
            if (b == 2) {
                return Byte.valueOf(dataInputStream.readByte());
            }
            if (b == 3) {
                return Integer.valueOf(dataInputStream.readInt());
            }
            if (b == 4) {
                return Long.valueOf(dataInputStream.readLong());
            }
            if (b == 5) {
                return Float.valueOf(dataInputStream.readFloat());
            }
            if (b == 6) {
                return Double.valueOf(dataInputStream.readDouble());
            }
            if (b == 7) {
                return dataInputStream.readUTF();
            }
            int i = 0;
            if (b == 8) {
                int i2 = dataInputStream.readInt();
                ?? r0 = new Boolean[i2];
                while (i < i2) {
                    r0[i] = Boolean.valueOf(dataInputStream.readBoolean());
                    i++;
                }
                return r0;
            }
            if (b == 9) {
                int i3 = dataInputStream.readInt();
                ?? r1 = new Byte[i3];
                while (i < i3) {
                    r1[i] = Byte.valueOf(dataInputStream.readByte());
                    i++;
                }
                return r1;
            }
            if (b == 10) {
                int i4 = dataInputStream.readInt();
                ?? r2 = new Integer[i4];
                while (i < i4) {
                    r2[i] = Integer.valueOf(dataInputStream.readInt());
                    i++;
                }
                return r2;
            }
            if (b == 11) {
                int i5 = dataInputStream.readInt();
                ?? r3 = new Long[i5];
                while (i < i5) {
                    r3[i] = Long.valueOf(dataInputStream.readLong());
                    i++;
                }
                return r3;
            }
            if (b == 12) {
                int i6 = dataInputStream.readInt();
                ?? r4 = new Float[i6];
                while (i < i6) {
                    r4[i] = Float.valueOf(dataInputStream.readFloat());
                    i++;
                }
                return r4;
            }
            if (b == 13) {
                int i7 = dataInputStream.readInt();
                ?? r5 = new Double[i7];
                while (i < i7) {
                    r5[i] = Double.valueOf(dataInputStream.readDouble());
                    i++;
                }
                return r5;
            }
            if (b != 14) {
                my1.k(b2.j(b, "Unsupported type "));
                return null;
            }
            int i8 = dataInputStream.readInt();
            ?? r6 = new String[i8];
            while (i < i8) {
                String utf = dataInputStream.readUTF();
                if (im0.c(utf, "androidx.work.Data-95ed6082-b8e9-46e8-a73f-ff56f00f5d9d")) {
                    utf = null;
                }
                r6[i] = utf;
                i++;
            }
            return r6;
        }

        public static final void b(DataOutputStream dataOutputStream, String str, Object obj) throws IOException {
            int i;
            if (obj == null) {
                dataOutputStream.writeByte(0);
            } else if (obj instanceof Boolean) {
                dataOutputStream.writeByte(1);
                dataOutputStream.writeBoolean(((Boolean) obj).booleanValue());
            } else if (obj instanceof Byte) {
                dataOutputStream.writeByte(2);
                dataOutputStream.writeByte(((Number) obj).byteValue());
            } else if (obj instanceof Integer) {
                dataOutputStream.writeByte(3);
                dataOutputStream.writeInt(((Number) obj).intValue());
            } else if (obj instanceof Long) {
                dataOutputStream.writeByte(4);
                dataOutputStream.writeLong(((Number) obj).longValue());
            } else if (obj instanceof Float) {
                dataOutputStream.writeByte(5);
                dataOutputStream.writeFloat(((Number) obj).floatValue());
            } else if (obj instanceof Double) {
                dataOutputStream.writeByte(6);
                dataOutputStream.writeDouble(((Number) obj).doubleValue());
            } else if (obj instanceof String) {
                dataOutputStream.writeByte(7);
                dataOutputStream.writeUTF((String) obj);
            } else {
                if (!(obj instanceof Object[])) {
                    cs.a(pj1.a(obj.getClass()).getSimpleName(), "Unsupported value type ");
                    return;
                }
                Object[] objArr = (Object[]) obj;
                ln lnVarA = pj1.a(objArr.getClass());
                if (lnVarA.equals(pj1.a(Boolean[].class))) {
                    i = 8;
                } else if (lnVarA.equals(pj1.a(Byte[].class))) {
                    i = 9;
                } else if (lnVarA.equals(pj1.a(Integer[].class))) {
                    i = 10;
                } else if (lnVarA.equals(pj1.a(Long[].class))) {
                    i = 11;
                } else if (lnVarA.equals(pj1.a(Float[].class))) {
                    i = 12;
                } else if (lnVarA.equals(pj1.a(Double[].class))) {
                    i = 13;
                } else {
                    if (!lnVarA.equals(pj1.a(String[].class))) {
                        cs.a(pj1.a(objArr.getClass()).getQualifiedName(), "Unsupported value type ");
                        return;
                    }
                    i = 14;
                }
                dataOutputStream.writeByte(i);
                dataOutputStream.writeInt(objArr.length);
                for (Object obj2 : objArr) {
                    if (i == 8) {
                        Boolean bool = obj2 instanceof Boolean ? (Boolean) obj2 : null;
                        dataOutputStream.writeBoolean(bool != null ? bool.booleanValue() : false);
                    } else if (i == 9) {
                        Byte b = obj2 instanceof Byte ? (Byte) obj2 : null;
                        dataOutputStream.writeByte(b != null ? b.byteValue() : (byte) 0);
                    } else if (i == 10) {
                        Integer num = obj2 instanceof Integer ? (Integer) obj2 : null;
                        dataOutputStream.writeInt(num != null ? num.intValue() : 0);
                    } else if (i == 11) {
                        Long l = obj2 instanceof Long ? (Long) obj2 : null;
                        dataOutputStream.writeLong(l != null ? l.longValue() : 0L);
                    } else if (i == 12) {
                        Float f = obj2 instanceof Float ? (Float) obj2 : null;
                        dataOutputStream.writeFloat(f != null ? f.floatValue() : qf.HUE_RED);
                    } else if (i == 13) {
                        Double d = obj2 instanceof Double ? (Double) obj2 : null;
                        dataOutputStream.writeDouble(d != null ? d.doubleValue() : 0.0d);
                    } else if (i == 14) {
                        String str2 = obj2 instanceof String ? (String) obj2 : null;
                        if (str2 == null) {
                            str2 = "androidx.work.Data-95ed6082-b8e9-46e8-a73f-ff56f00f5d9d";
                        }
                        dataOutputStream.writeUTF(str2);
                    }
                }
            }
            dataOutputStream.writeUTF(str);
        }

        public final Data fromByteArray(byte[] bArr) {
            bArr.getClass();
            if (bArr.length > 10240) {
                my1.k("Data cannot occupy more than 10240 bytes when serialized");
                return null;
            }
            if (bArr.length == 0) {
                return Data.EMPTY;
            }
            LinkedHashMap linkedHashMap = new LinkedHashMap();
            try {
                ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream(bArr);
                byte[] bArr2 = new byte[2];
                byteArrayInputStream.read(bArr2);
                int i = 0;
                boolean z = bArr2[0] == -84 && bArr2[1] == -19;
                byteArrayInputStream.reset();
                if (z) {
                    ObjectInputStream objectInputStream = new ObjectInputStream(byteArrayInputStream);
                    try {
                        int i2 = objectInputStream.readInt();
                        while (i < i2) {
                            linkedHashMap.put(objectInputStream.readUTF(), objectInputStream.readObject());
                            i++;
                        }
                        objectInputStream.close();
                    } catch (Throwable th) {
                        try {
                            throw th;
                        } catch (Throwable th2) {
                            y23.j(objectInputStream, th);
                            throw th2;
                        }
                    }
                } else {
                    DataInputStream dataInputStream = new DataInputStream(byteArrayInputStream);
                    try {
                        short s = dataInputStream.readShort();
                        if (s != -21521) {
                            throw new IllegalStateException(b2.j(s, "Magic number doesn't match: ").toString());
                        }
                        short s2 = dataInputStream.readShort();
                        if (s2 != 1) {
                            throw new IllegalStateException(b2.j(s2, "Unsupported version number: ").toString());
                        }
                        int i3 = dataInputStream.readInt();
                        while (i < i3) {
                            linkedHashMap.put(dataInputStream.readUTF(), a(dataInputStream, dataInputStream.readByte()));
                            i++;
                        }
                        dataInputStream.close();
                    } catch (Throwable th3) {
                        try {
                            throw th3;
                        } catch (Throwable th4) {
                            y23.j(dataInputStream, th3);
                            throw th4;
                        }
                    }
                }
            } catch (IOException e) {
                Logger.get().error(Data_Kt.a, "Error in Data#fromByteArray: ", e);
            } catch (ClassNotFoundException e2) {
                Logger.get().error(Data_Kt.a, "Error in Data#fromByteArray: ", e2);
            }
            return new Data(linkedHashMap);
        }

        public final byte[] toByteArrayInternalV0(Data data) {
            data.getClass();
            try {
                ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                try {
                    ObjectOutputStream objectOutputStream = new ObjectOutputStream(byteArrayOutputStream);
                    try {
                        objectOutputStream.writeInt(data.size());
                        for (Map.Entry entry : data.a.entrySet()) {
                            String str = (String) entry.getKey();
                            Object value = entry.getValue();
                            objectOutputStream.writeUTF(str);
                            objectOutputStream.writeObject(value);
                        }
                        objectOutputStream.close();
                        byteArrayOutputStream.close();
                        if (byteArrayOutputStream.size() > 10240) {
                            throw new IllegalStateException("Data cannot occupy more than 10240 bytes when serialized");
                        }
                        byte[] byteArray = byteArrayOutputStream.toByteArray();
                        byteArray.getClass();
                        return byteArray;
                    } catch (Throwable th) {
                        try {
                            throw th;
                        } catch (Throwable th2) {
                            y23.j(objectOutputStream, th);
                            throw th2;
                        }
                    }
                } catch (Throwable th3) {
                    try {
                        throw th3;
                    } catch (Throwable th4) {
                        y23.j(byteArrayOutputStream, th3);
                        throw th4;
                    }
                }
            } catch (IOException e) {
                Logger.get().error(Data_Kt.a, "Error in Data#toByteArray: ", e);
                return new byte[0];
            }
        }

        public final byte[] toByteArrayInternalV1(Data data) {
            data.getClass();
            try {
                ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                DataOutputStream dataOutputStream = new DataOutputStream(byteArrayOutputStream);
                try {
                    dataOutputStream.writeShort(-21521);
                    dataOutputStream.writeShort(1);
                    dataOutputStream.writeInt(data.size());
                    for (Map.Entry entry : data.a.entrySet()) {
                        b(dataOutputStream, (String) entry.getKey(), entry.getValue());
                    }
                    dataOutputStream.flush();
                    if (dataOutputStream.size() > 10240) {
                        throw new IllegalStateException("Data cannot occupy more than 10240 bytes when serialized");
                    }
                    byte[] byteArray = byteArrayOutputStream.toByteArray();
                    dataOutputStream.close();
                    byteArray.getClass();
                    return byteArray;
                } catch (Throwable th) {
                    try {
                        throw th;
                    } catch (Throwable th2) {
                        y23.j(dataOutputStream, th);
                        throw th2;
                    }
                }
            } catch (IOException e) {
                Logger.get().error(Data_Kt.a, "Error in Data#toByteArray: ", e);
                return new byte[0];
            }
        }

        private Companion() {
        }
    }

    public Data(Map<String, ?> map) {
        map.getClass();
        this.a = new HashMap(map);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final LinkedHashMap a = new LinkedHashMap();

        public final Data build() {
            Data data = new Data(this.a);
            Data.Companion.toByteArrayInternalV1(data);
            return data;
        }

        public final Builder put(String str, Object obj) {
            Object[] objArr;
            str.getClass();
            if (obj == null) {
                obj = null;
            } else {
                ln lnVarA = pj1.a(obj.getClass());
                if (!lnVarA.equals(pj1.a(Boolean.TYPE)) && !lnVarA.equals(pj1.a(Byte.TYPE)) && !lnVarA.equals(pj1.a(Integer.TYPE)) && !lnVarA.equals(pj1.a(Long.TYPE)) && !lnVarA.equals(pj1.a(Float.TYPE)) && !lnVarA.equals(pj1.a(Double.TYPE)) && !lnVarA.equals(pj1.a(String.class)) && !lnVarA.equals(pj1.a(Boolean[].class)) && !lnVarA.equals(pj1.a(Byte[].class)) && !lnVarA.equals(pj1.a(Integer[].class)) && !lnVarA.equals(pj1.a(Long[].class)) && !lnVarA.equals(pj1.a(Float[].class)) && !lnVarA.equals(pj1.a(Double[].class)) && !lnVarA.equals(pj1.a(String[].class))) {
                    int i = 0;
                    if (lnVarA.equals(pj1.a(boolean[].class))) {
                        boolean[] zArr = (boolean[]) obj;
                        String str2 = Data_Kt.a;
                        int length = zArr.length;
                        objArr = new Boolean[length];
                        while (i < length) {
                            objArr[i] = Boolean.valueOf(zArr[i]);
                            i++;
                        }
                    } else if (lnVarA.equals(pj1.a(byte[].class))) {
                        byte[] bArr = (byte[]) obj;
                        String str3 = Data_Kt.a;
                        int length2 = bArr.length;
                        objArr = new Byte[length2];
                        while (i < length2) {
                            objArr[i] = Byte.valueOf(bArr[i]);
                            i++;
                        }
                    } else if (lnVarA.equals(pj1.a(int[].class))) {
                        int[] iArr = (int[]) obj;
                        String str4 = Data_Kt.a;
                        int length3 = iArr.length;
                        objArr = new Integer[length3];
                        while (i < length3) {
                            objArr[i] = Integer.valueOf(iArr[i]);
                            i++;
                        }
                    } else if (lnVarA.equals(pj1.a(long[].class))) {
                        long[] jArr = (long[]) obj;
                        String str5 = Data_Kt.a;
                        int length4 = jArr.length;
                        objArr = new Long[length4];
                        while (i < length4) {
                            objArr[i] = Long.valueOf(jArr[i]);
                            i++;
                        }
                    } else if (lnVarA.equals(pj1.a(float[].class))) {
                        float[] fArr = (float[]) obj;
                        String str6 = Data_Kt.a;
                        int length5 = fArr.length;
                        objArr = new Float[length5];
                        while (i < length5) {
                            objArr[i] = Float.valueOf(fArr[i]);
                            i++;
                        }
                    } else {
                        if (!lnVarA.equals(pj1.a(double[].class))) {
                            cs.i("Key ", str, " has invalid type ", lnVarA);
                            return null;
                        }
                        double[] dArr = (double[]) obj;
                        String str7 = Data_Kt.a;
                        int length6 = dArr.length;
                        objArr = new Double[length6];
                        while (i < length6) {
                            objArr[i] = Double.valueOf(dArr[i]);
                            i++;
                        }
                    }
                    obj = objArr;
                }
            }
            this.a.put(str, obj);
            return this;
        }

        public final Builder putAll(Map<String, ? extends Object> map) {
            map.getClass();
            for (Map.Entry<String, ? extends Object> entry : map.entrySet()) {
                put(entry.getKey(), entry.getValue());
            }
            return this;
        }

        public final Builder putBoolean(String str, boolean z) {
            str.getClass();
            this.a.put(str, Boolean.valueOf(z));
            return this;
        }

        public final Builder putBooleanArray(String str, boolean[] zArr) {
            str.getClass();
            zArr.getClass();
            String str2 = Data_Kt.a;
            int length = zArr.length;
            Boolean[] boolArr = new Boolean[length];
            for (int i = 0; i < length; i++) {
                boolArr[i] = Boolean.valueOf(zArr[i]);
            }
            this.a.put(str, boolArr);
            return this;
        }

        public final Builder putByte(String str, byte b) {
            str.getClass();
            this.a.put(str, Byte.valueOf(b));
            return this;
        }

        public final Builder putByteArray(String str, byte[] bArr) {
            str.getClass();
            bArr.getClass();
            String str2 = Data_Kt.a;
            int length = bArr.length;
            Byte[] bArr2 = new Byte[length];
            for (int i = 0; i < length; i++) {
                bArr2[i] = Byte.valueOf(bArr[i]);
            }
            this.a.put(str, bArr2);
            return this;
        }

        public final Builder putDouble(String str, double d) {
            str.getClass();
            this.a.put(str, Double.valueOf(d));
            return this;
        }

        public final Builder putDoubleArray(String str, double[] dArr) {
            str.getClass();
            dArr.getClass();
            String str2 = Data_Kt.a;
            int length = dArr.length;
            Double[] dArr2 = new Double[length];
            for (int i = 0; i < length; i++) {
                dArr2[i] = Double.valueOf(dArr[i]);
            }
            this.a.put(str, dArr2);
            return this;
        }

        public final Builder putFloat(String str, float f) {
            str.getClass();
            this.a.put(str, Float.valueOf(f));
            return this;
        }

        public final Builder putFloatArray(String str, float[] fArr) {
            str.getClass();
            fArr.getClass();
            String str2 = Data_Kt.a;
            int length = fArr.length;
            Float[] fArr2 = new Float[length];
            for (int i = 0; i < length; i++) {
                fArr2[i] = Float.valueOf(fArr[i]);
            }
            this.a.put(str, fArr2);
            return this;
        }

        public final Builder putInt(String str, int i) {
            str.getClass();
            this.a.put(str, Integer.valueOf(i));
            return this;
        }

        public final Builder putIntArray(String str, int[] iArr) {
            str.getClass();
            iArr.getClass();
            String str2 = Data_Kt.a;
            int length = iArr.length;
            Integer[] numArr = new Integer[length];
            for (int i = 0; i < length; i++) {
                numArr[i] = Integer.valueOf(iArr[i]);
            }
            this.a.put(str, numArr);
            return this;
        }

        public final Builder putLong(String str, long j) {
            str.getClass();
            this.a.put(str, Long.valueOf(j));
            return this;
        }

        public final Builder putLongArray(String str, long[] jArr) {
            str.getClass();
            jArr.getClass();
            String str2 = Data_Kt.a;
            int length = jArr.length;
            Long[] lArr = new Long[length];
            for (int i = 0; i < length; i++) {
                lArr[i] = Long.valueOf(jArr[i]);
            }
            this.a.put(str, lArr);
            return this;
        }

        public final Builder putString(String str, String str2) {
            str.getClass();
            this.a.put(str, str2);
            return this;
        }

        public final Builder putStringArray(String str, String[] strArr) {
            str.getClass();
            strArr.getClass();
            this.a.put(str, strArr);
            return this;
        }

        public final Builder putAll(Data data) {
            data.getClass();
            putAll(data.a);
            return this;
        }
    }
}
