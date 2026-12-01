package com.google.crypto.tink.shaded.protobuf;

import com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite;
import defpackage.db;
import defpackage.jg2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.t31;
import defpackage.yq0;
import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
final class FieldSet<T extends FieldDescriptorLite<T>> {
    public static final FieldSet d = new FieldSet(0);
    public final e3 a;
    public boolean b;
    public boolean c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FieldDescriptorLite<T extends FieldDescriptorLite<T>> extends Comparable<T> {
        boolean a();

        WireFormat.FieldType c();

        GeneratedMessageLite.Builder d(MessageLite.Builder builder, MessageLite messageLite);

        WireFormat.JavaType f();

        int getNumber();

        boolean isPacked();
    }

    public FieldSet(int i) {
        int i2 = f3.g;
        this.a = new e3();
        makeImmutable();
        makeImmutable();
    }

    public static int b(WireFormat.FieldType fieldType, int i, Object obj) {
        int iComputeTagSize = CodedOutputStream.computeTagSize(i);
        if (fieldType == WireFormat.FieldType.GROUP) {
            iComputeTagSize *= 2;
        }
        return iComputeTagSize + c(fieldType, obj);
    }

    public static int c(WireFormat.FieldType fieldType, Object obj) {
        switch (w1.b[fieldType.ordinal()]) {
            case 1:
                return CodedOutputStream.computeDoubleSizeNoTag(((Double) obj).doubleValue());
            case 2:
                return CodedOutputStream.computeFloatSizeNoTag(((Float) obj).floatValue());
            case 3:
                return CodedOutputStream.computeInt64SizeNoTag(((Long) obj).longValue());
            case 4:
                return CodedOutputStream.computeUInt64SizeNoTag(((Long) obj).longValue());
            case 5:
                return CodedOutputStream.computeInt32SizeNoTag(((Integer) obj).intValue());
            case 6:
                return CodedOutputStream.computeFixed64SizeNoTag(((Long) obj).longValue());
            case 7:
                return CodedOutputStream.computeFixed32SizeNoTag(((Integer) obj).intValue());
            case 8:
                return CodedOutputStream.computeBoolSizeNoTag(((Boolean) obj).booleanValue());
            case 9:
                return CodedOutputStream.computeGroupSizeNoTag((MessageLite) obj);
            case 10:
                return obj instanceof LazyField ? CodedOutputStream.computeLazyFieldSizeNoTag((LazyField) obj) : CodedOutputStream.computeMessageSizeNoTag((MessageLite) obj);
            case 11:
                return obj instanceof ByteString ? CodedOutputStream.computeBytesSizeNoTag((ByteString) obj) : CodedOutputStream.computeStringSizeNoTag((String) obj);
            case 12:
                return obj instanceof ByteString ? CodedOutputStream.computeBytesSizeNoTag((ByteString) obj) : CodedOutputStream.computeByteArraySizeNoTag((byte[]) obj);
            case 13:
                return CodedOutputStream.computeUInt32SizeNoTag(((Integer) obj).intValue());
            case 14:
                return CodedOutputStream.computeSFixed32SizeNoTag(((Integer) obj).intValue());
            case 15:
                return CodedOutputStream.computeSFixed64SizeNoTag(((Long) obj).longValue());
            case 16:
                return CodedOutputStream.computeSInt32SizeNoTag(((Integer) obj).intValue());
            case 17:
                return CodedOutputStream.computeSInt64SizeNoTag(((Long) obj).longValue());
            case 18:
                return obj instanceof Internal.EnumLite ? CodedOutputStream.computeEnumSizeNoTag(((Internal.EnumLite) obj).getNumber()) : CodedOutputStream.computeEnumSizeNoTag(((Integer) obj).intValue());
            default:
                t31.b("There is no way to get here, but the compiler thinks otherwise.");
                return 0;
        }
    }

    public static int computeFieldSize(FieldDescriptorLite<?> fieldDescriptorLite, Object obj) {
        WireFormat.FieldType fieldTypeC = fieldDescriptorLite.c();
        int number = fieldDescriptorLite.getNumber();
        if (!fieldDescriptorLite.a()) {
            return b(fieldTypeC, number, obj);
        }
        List list = (List) obj;
        int size = list.size();
        int i = 0;
        if (!fieldDescriptorLite.isPacked()) {
            int iB = 0;
            while (i < size) {
                iB += b(fieldTypeC, number, list.get(i));
                i++;
            }
            return iB;
        }
        if (list.isEmpty()) {
            return 0;
        }
        int iC = 0;
        while (i < size) {
            iC += c(fieldTypeC, list.get(i));
            i++;
        }
        return CodedOutputStream.computeUInt32SizeNoTag(iC) + CodedOutputStream.computeTagSize(number) + iC;
    }

    public static <T extends FieldDescriptorLite<T>> FieldSet<T> emptySet() {
        return d;
    }

    private int getMessageSetSerializedSize(Map.Entry<T, Object> entry) {
        T key = entry.getKey();
        Object value = entry.getValue();
        if (key.f() != WireFormat.JavaType.MESSAGE || key.a() || key.isPacked()) {
            return computeFieldSize(key, value);
        }
        return value instanceof LazyField ? CodedOutputStream.computeLazyFieldMessageSetExtensionSize(entry.getKey().getNumber(), (LazyField) value) : CodedOutputStream.computeMessageSetExtensionSize(entry.getKey().getNumber(), (MessageLite) value);
    }

    /* JADX WARN: Code duplicated, block: B:9:0x0024  */
    public static void h(FieldDescriptorLite fieldDescriptorLite, Object obj) {
        boolean z;
        WireFormat.FieldType fieldTypeC = fieldDescriptorLite.c();
        Charset charset = Internal.a;
        obj.getClass();
        switch (w1.a[fieldTypeC.getJavaType().ordinal()]) {
            case 1:
                z = obj instanceof Integer;
                break;
            case 2:
                z = obj instanceof Long;
                break;
            case 3:
                z = obj instanceof Float;
                break;
            case 4:
                z = obj instanceof Double;
                break;
            case 5:
                z = obj instanceof Boolean;
                break;
            case 6:
                z = obj instanceof String;
                break;
            case 7:
                if ((obj instanceof ByteString) || (obj instanceof byte[])) {
                    z = true;
                } else {
                    z = false;
                }
                break;
            case 8:
                if ((obj instanceof Integer) || (obj instanceof Internal.EnumLite)) {
                    z = true;
                } else {
                    z = false;
                }
                break;
            case 9:
                if ((obj instanceof MessageLite) || (obj instanceof LazyField)) {
                    z = true;
                } else {
                    z = false;
                }
                break;
            default:
                z = false;
                break;
        }
        if (z) {
            return;
        }
        jj1.k("Wrong object type used with protocol message reflection.\nField number: %d, field java type: %s, value type: %s\n", new Object[]{Integer.valueOf(fieldDescriptorLite.getNumber()), fieldDescriptorLite.c().getJavaType(), obj.getClass().getName()});
    }

    public static void i(CodedOutputStream codedOutputStream, WireFormat.FieldType fieldType, int i, Object obj) {
        if (fieldType == WireFormat.FieldType.GROUP) {
            codedOutputStream.writeGroup(i, (MessageLite) obj);
        } else {
            codedOutputStream.writeTag(i, fieldType.getWireType());
            j(codedOutputStream, fieldType, obj);
        }
    }

    private static <T extends FieldDescriptorLite<T>> boolean isInitialized(Map.Entry<T, Object> entry) {
        boolean zIsInitialized;
        T key = entry.getKey();
        if (key.f() == WireFormat.JavaType.MESSAGE) {
            if (!key.a()) {
                Object value = entry.getValue();
                if (value instanceof MessageLiteOrBuilder) {
                    return ((MessageLiteOrBuilder) value).isInitialized();
                }
                if (value instanceof LazyField) {
                    return true;
                }
                jj1.h("Wrong object type used with protocol message reflection.");
                return false;
            }
            List list = (List) entry.getValue();
            int size = list.size();
            for (int i = 0; i < size; i++) {
                Object obj = list.get(i);
                if (obj instanceof MessageLiteOrBuilder) {
                    zIsInitialized = ((MessageLiteOrBuilder) obj).isInitialized();
                } else {
                    if (!(obj instanceof LazyField)) {
                        jj1.h("Wrong object type used with protocol message reflection.");
                        return false;
                    }
                    zIsInitialized = true;
                }
                if (!zIsInitialized) {
                    return false;
                }
            }
        }
        return true;
    }

    public static void j(CodedOutputStream codedOutputStream, WireFormat.FieldType fieldType, Object obj) {
        switch (w1.b[fieldType.ordinal()]) {
            case 1:
                codedOutputStream.writeDoubleNoTag(((Double) obj).doubleValue());
                break;
            case 2:
                codedOutputStream.writeFloatNoTag(((Float) obj).floatValue());
                break;
            case 3:
                codedOutputStream.writeInt64NoTag(((Long) obj).longValue());
                break;
            case 4:
                codedOutputStream.writeUInt64NoTag(((Long) obj).longValue());
                break;
            case 5:
                codedOutputStream.writeInt32NoTag(((Integer) obj).intValue());
                break;
            case 6:
                codedOutputStream.writeFixed64NoTag(((Long) obj).longValue());
                break;
            case 7:
                codedOutputStream.writeFixed32NoTag(((Integer) obj).intValue());
                break;
            case 8:
                codedOutputStream.writeBoolNoTag(((Boolean) obj).booleanValue());
                break;
            case 9:
                codedOutputStream.writeGroupNoTag((MessageLite) obj);
                break;
            case 10:
                codedOutputStream.writeMessageNoTag((MessageLite) obj);
                break;
            case 11:
                if (!(obj instanceof ByteString)) {
                    codedOutputStream.writeStringNoTag((String) obj);
                } else {
                    codedOutputStream.writeBytesNoTag((ByteString) obj);
                }
                break;
            case 12:
                if (!(obj instanceof ByteString)) {
                    codedOutputStream.writeByteArrayNoTag((byte[]) obj);
                } else {
                    codedOutputStream.writeBytesNoTag((ByteString) obj);
                }
                break;
            case 13:
                codedOutputStream.writeUInt32NoTag(((Integer) obj).intValue());
                break;
            case 14:
                codedOutputStream.writeSFixed32NoTag(((Integer) obj).intValue());
                break;
            case 15:
                codedOutputStream.writeSFixed64NoTag(((Long) obj).longValue());
                break;
            case 16:
                codedOutputStream.writeSInt32NoTag(((Integer) obj).intValue());
                break;
            case 17:
                codedOutputStream.writeSInt64NoTag(((Long) obj).longValue());
                break;
            case 18:
                if (!(obj instanceof Internal.EnumLite)) {
                    codedOutputStream.writeEnumNoTag(((Integer) obj).intValue());
                } else {
                    codedOutputStream.writeEnumNoTag(((Internal.EnumLite) obj).getNumber());
                }
                break;
        }
    }

    public static <T extends FieldDescriptorLite<T>> x1 newBuilder() {
        int i = f3.g;
        new e3();
        return new x1();
    }

    public static <T extends FieldDescriptorLite<T>> FieldSet<T> newFieldSet() {
        return new FieldSet<>();
    }

    public static Object readPrimitiveField(CodedInputStream codedInputStream, WireFormat.FieldType fieldType, boolean z) {
        return z ? WireFormat.a(codedInputStream, fieldType, jg2.STRICT) : WireFormat.a(codedInputStream, fieldType, jg2.LOOSE);
    }

    public static void writeField(FieldDescriptorLite<?> fieldDescriptorLite, Object obj, CodedOutputStream codedOutputStream) {
        WireFormat.FieldType fieldTypeC = fieldDescriptorLite.c();
        int number = fieldDescriptorLite.getNumber();
        if (!fieldDescriptorLite.a()) {
            if (obj instanceof LazyField) {
                i(codedOutputStream, fieldTypeC, number, ((LazyField) obj).getValue());
                return;
            } else {
                i(codedOutputStream, fieldTypeC, number, obj);
                return;
            }
        }
        List list = (List) obj;
        int size = list.size();
        int i = 0;
        if (!fieldDescriptorLite.isPacked()) {
            while (i < size) {
                i(codedOutputStream, fieldTypeC, number, list.get(i));
                i++;
            }
        } else {
            if (list.isEmpty()) {
                return;
            }
            codedOutputStream.writeTag(number, 2);
            int iC = 0;
            for (int i2 = 0; i2 < size; i2++) {
                iC += c(fieldTypeC, list.get(i2));
            }
            codedOutputStream.writeUInt32NoTag(iC);
            while (i < size) {
                j(codedOutputStream, fieldTypeC, list.get(i));
                i++;
            }
        }
    }

    private void writeMessageSetTo(Map.Entry<T, Object> entry, CodedOutputStream codedOutputStream) {
        T key = entry.getKey();
        if (key.f() != WireFormat.JavaType.MESSAGE || key.a() || key.isPacked()) {
            writeField(key, entry.getValue(), codedOutputStream);
            return;
        }
        Object value = entry.getValue();
        if (!(value instanceof LazyField)) {
            codedOutputStream.writeMessageSetExtension(entry.getKey().getNumber(), (MessageLite) value);
        } else {
            codedOutputStream.writeRawMessageSetExtension(entry.getKey().getNumber(), ((LazyField) value).toByteString());
        }
    }

    public final void a(FieldDescriptorLite fieldDescriptorLite, Object obj) {
        List arrayList;
        if (!fieldDescriptorLite.a()) {
            jj1.h("addRepeatedField() can only be called on repeated fields.");
            return;
        }
        h(fieldDescriptorLite, obj);
        Object objD = d(fieldDescriptorLite);
        if (objD == null) {
            arrayList = new ArrayList();
            this.a.f(fieldDescriptorLite, arrayList);
        } else {
            arrayList = (List) objD;
        }
        arrayList.add(obj);
    }

    public void clear() {
        this.a.clear();
        this.c = false;
    }

    /* JADX INFO: renamed from: clone, reason: merged with bridge method [inline-methods] */
    public FieldSet<T> m68clone() {
        FieldSet<T> fieldSetNewFieldSet = newFieldSet();
        e3 e3Var = this.a;
        int size = e3Var.a.size();
        for (int i = 0; i < size; i++) {
            Map.Entry entryC = e3Var.c(i);
            fieldSetNewFieldSet.g((FieldDescriptorLite) entryC.getKey(), entryC.getValue());
        }
        for (Map.Entry entry : e3Var.d()) {
            fieldSetNewFieldSet.g((FieldDescriptorLite) entry.getKey(), entry.getValue());
        }
        fieldSetNewFieldSet.c = this.c;
        return fieldSetNewFieldSet;
    }

    public final Object d(FieldDescriptorLite fieldDescriptorLite) {
        Object obj = this.a.get(fieldDescriptorLite);
        return obj instanceof LazyField ? ((LazyField) obj).getValue() : obj;
    }

    public final void e(FieldSet fieldSet) {
        e3 e3Var;
        int size = fieldSet.a.a.size();
        int i = 0;
        while (true) {
            e3Var = fieldSet.a;
            if (i >= size) {
                break;
            }
            f(e3Var.c(i));
            i++;
        }
        Iterator it = e3Var.d().iterator();
        while (it.hasNext()) {
            f((Map.Entry) it.next());
        }
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof FieldSet) {
            return this.a.equals(((FieldSet) obj).a);
        }
        return false;
    }

    public final void f(Map.Entry entry) {
        FieldDescriptorLite fieldDescriptorLite = (FieldDescriptorLite) entry.getKey();
        Object value = entry.getValue();
        boolean z = value instanceof LazyField;
        boolean zA = fieldDescriptorLite.a();
        e3 e3Var = this.a;
        if (zA) {
            if (z) {
                my1.k("Lazy fields can not be repeated");
                return;
            }
            Object objD = d(fieldDescriptorLite);
            if (objD == null) {
                objD = new ArrayList();
            }
            for (Object obj : (List) value) {
                List list = (List) objD;
                if (obj instanceof byte[]) {
                    byte[] bArr = (byte[]) obj;
                    byte[] bArr2 = new byte[bArr.length];
                    System.arraycopy(bArr, 0, bArr2, 0, bArr.length);
                    obj = bArr2;
                }
                list.add(obj);
            }
            e3Var.f(fieldDescriptorLite, objD);
            return;
        }
        if (fieldDescriptorLite.f() != WireFormat.JavaType.MESSAGE) {
            if (z) {
                my1.k("Lazy fields must be message-valued");
                return;
            }
            if (value instanceof byte[]) {
                byte[] bArr3 = (byte[]) value;
                byte[] bArr4 = new byte[bArr3.length];
                System.arraycopy(bArr3, 0, bArr4, 0, bArr3.length);
                value = bArr4;
            }
            e3Var.f(fieldDescriptorLite, value);
            return;
        }
        Object objD2 = d(fieldDescriptorLite);
        if (objD2 != null) {
            if (z) {
                value = ((LazyField) value).getValue();
            }
            e3Var.f(fieldDescriptorLite, fieldDescriptorLite.d(((MessageLite) objD2).toBuilder(), (MessageLite) value).build());
            return;
        }
        if (value instanceof byte[]) {
            byte[] bArr5 = (byte[]) value;
            byte[] bArr6 = new byte[bArr5.length];
            System.arraycopy(bArr5, 0, bArr6, 0, bArr5.length);
            value = bArr6;
        }
        e3Var.f(fieldDescriptorLite, value);
        if (z) {
            this.c = true;
        }
    }

    public final void g(FieldDescriptorLite fieldDescriptorLite, Object obj) {
        if (!fieldDescriptorLite.a()) {
            h(fieldDescriptorLite, obj);
        } else {
            if (!(obj instanceof List)) {
                jj1.h("Wrong object type used with protocol message reflection.");
                return;
            }
            ArrayList arrayList = new ArrayList();
            arrayList.addAll((List) obj);
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj2 = arrayList.get(i);
                i++;
                h(fieldDescriptorLite, obj2);
            }
            obj = arrayList;
        }
        if (obj instanceof LazyField) {
            this.c = true;
        }
        this.a.f(fieldDescriptorLite, obj);
    }

    public int getSerializedSize() {
        e3 e3Var = this.a;
        int size = e3Var.a.size();
        int iComputeFieldSize = 0;
        for (int i = 0; i < size; i++) {
            Map.Entry entryC = e3Var.c(i);
            iComputeFieldSize += computeFieldSize((FieldDescriptorLite) entryC.getKey(), entryC.getValue());
        }
        for (Map.Entry entry : e3Var.d()) {
            iComputeFieldSize += computeFieldSize((FieldDescriptorLite) entry.getKey(), entry.getValue());
        }
        return iComputeFieldSize;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public boolean isImmutable() {
        return this.b;
    }

    public Iterator<Map.Entry<T, Object>> iterator() {
        e3 e3Var = this.a;
        if (e3Var.isEmpty()) {
            return Collections.emptyIterator();
        }
        return this.c ? new yq0(((db) e3Var.entrySet()).iterator()) : ((db) e3Var.entrySet()).iterator();
    }

    public void makeImmutable() {
        if (this.b) {
            return;
        }
        e3 e3Var = this.a;
        int size = e3Var.a.size();
        for (int i = 0; i < size; i++) {
            Map.Entry entryC = e3Var.c(i);
            if (entryC.getValue() instanceof GeneratedMessageLite) {
                ((GeneratedMessageLite) entryC.getValue()).makeImmutable();
            }
        }
        if (!e3Var.c) {
            for (int i2 = 0; i2 < e3Var.a.size(); i2++) {
                Map.Entry entryC2 = e3Var.c(i2);
                if (((FieldDescriptorLite) entryC2.getKey()).a()) {
                    entryC2.setValue(Collections.unmodifiableList((List) entryC2.getValue()));
                }
            }
            for (Map.Entry entry : e3Var.d()) {
                if (((FieldDescriptorLite) entry.getKey()).a()) {
                    entry.setValue(Collections.unmodifiableList((List) entry.getValue()));
                }
            }
        }
        if (!e3Var.c) {
            e3Var.b = e3Var.b.isEmpty() ? Collections.EMPTY_MAP : Collections.unmodifiableMap(e3Var.b);
            e3Var.e = e3Var.e.isEmpty() ? Collections.EMPTY_MAP : Collections.unmodifiableMap(e3Var.e);
            e3Var.c = true;
        }
        this.b = true;
    }

    public void writeTo(CodedOutputStream codedOutputStream) {
        e3 e3Var = this.a;
        int size = e3Var.a.size();
        for (int i = 0; i < size; i++) {
            Map.Entry entryC = e3Var.c(i);
            writeField((FieldDescriptorLite) entryC.getKey(), entryC.getValue(), codedOutputStream);
        }
        for (Map.Entry entry : e3Var.d()) {
            writeField((FieldDescriptorLite) entry.getKey(), entry.getValue(), codedOutputStream);
        }
    }

    private FieldSet() {
        int i = f3.g;
        this.a = new e3();
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public int getMessageSetSerializedSize() {
        f3 f3Var = this.a;
        int size = f3Var.a.size();
        int messageSetSerializedSize = 0;
        for (int i = 0; i < size; i++) {
            messageSetSerializedSize += getMessageSetSerializedSize(f3Var.c(i));
        }
        Iterator it = f3Var.d().iterator();
        while (it.hasNext()) {
            messageSetSerializedSize += getMessageSetSerializedSize((Map.Entry) it.next());
        }
        return messageSetSerializedSize;
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public void writeMessageSetTo(CodedOutputStream codedOutputStream) {
        f3 f3Var = this.a;
        int size = f3Var.a.size();
        for (int i = 0; i < size; i++) {
            writeMessageSetTo(f3Var.c(i), codedOutputStream);
        }
        Iterator it = f3Var.d().iterator();
        while (it.hasNext()) {
            writeMessageSetTo((Map.Entry) it.next(), codedOutputStream);
        }
    }

    public boolean isInitialized() {
        e3 e3Var = this.a;
        int size = e3Var.a.size();
        for (int i = 0; i < size; i++) {
            if (!isInitialized(e3Var.c(i))) {
                return false;
            }
        }
        Iterator it = e3Var.d().iterator();
        while (it.hasNext()) {
            if (!isInitialized((Map.Entry) it.next())) {
                return false;
            }
        }
        return true;
    }
}
