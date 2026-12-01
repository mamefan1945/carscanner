package com.google.crypto.tink.shaded.protobuf;

import defpackage.br1;
import defpackage.ee1;
import defpackage.jj1;
import defpackage.ki2;
import defpackage.my1;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class p1 {
    public GeneratedMessageLite.GeneratedExtension a(ExtensionRegistryLite extensionRegistryLite, MessageLite messageLite, int i) {
        return extensionRegistryLite.findLiteExtensionByNumber(messageLite, i);
    }

    public FieldSet b(Object obj) {
        return ((GeneratedMessageLite.ExtendableMessage) obj).k();
    }

    public Object c(Object obj, r rVar, GeneratedMessageLite.GeneratedExtension generatedExtension, ExtensionRegistryLite extensionRegistryLite, FieldSet fieldSet, Object obj2, q3 q3Var) throws InvalidProtocolBufferException {
        Object objD;
        ArrayList arrayList;
        CodedInputStream codedInputStream = rVar.a;
        int number = generatedExtension.getNumber();
        b2 b2Var = generatedExtension.d;
        Object objValueOf = null;
        if (b2Var.d && b2Var.e) {
            switch (q1.a[generatedExtension.getLiteType().ordinal()]) {
                case 1:
                    arrayList = new ArrayList();
                    rVar.g(arrayList);
                    break;
                case 2:
                    arrayList = new ArrayList();
                    rVar.l(arrayList);
                    break;
                case 3:
                    arrayList = new ArrayList();
                    rVar.n(arrayList);
                    break;
                case 4:
                    arrayList = new ArrayList();
                    rVar.v(arrayList);
                    break;
                case 5:
                    arrayList = new ArrayList();
                    rVar.m(arrayList);
                    break;
                case 6:
                    arrayList = new ArrayList();
                    rVar.k(arrayList);
                    break;
                case 7:
                    arrayList = new ArrayList();
                    rVar.j(arrayList);
                    break;
                case 8:
                    arrayList = new ArrayList();
                    rVar.d(arrayList);
                    break;
                case 9:
                    arrayList = new ArrayList();
                    rVar.u(arrayList);
                    break;
                case 10:
                    arrayList = new ArrayList();
                    rVar.p(arrayList);
                    break;
                case 11:
                    arrayList = new ArrayList();
                    rVar.q(arrayList);
                    break;
                case 12:
                    arrayList = new ArrayList();
                    rVar.r(arrayList);
                    break;
                case 13:
                    arrayList = new ArrayList();
                    rVar.s(arrayList);
                    break;
                case 14:
                    arrayList = new ArrayList();
                    rVar.h(arrayList);
                    obj2 = d3.k(obj, number, arrayList, b2Var.a, obj2, q3Var);
                    break;
                default:
                    jj1.c(b2Var.c, "Type cannot be packed: ");
                    return null;
            }
            fieldSet.g(b2Var, arrayList);
            return obj2;
        }
        if (generatedExtension.getLiteType() != WireFormat.FieldType.ENUM) {
            switch (q1.a[generatedExtension.getLiteType().ordinal()]) {
                case 1:
                    rVar.x(1);
                    objValueOf = Double.valueOf(codedInputStream.readDouble());
                    break;
                case 2:
                    rVar.x(5);
                    objValueOf = Float.valueOf(codedInputStream.readFloat());
                    break;
                case 3:
                    rVar.x(0);
                    objValueOf = Long.valueOf(codedInputStream.readInt64());
                    break;
                case 4:
                    rVar.x(0);
                    objValueOf = Long.valueOf(codedInputStream.readUInt64());
                    break;
                case 5:
                    rVar.x(0);
                    objValueOf = Integer.valueOf(codedInputStream.readInt32());
                    break;
                case 6:
                    rVar.x(1);
                    objValueOf = Long.valueOf(codedInputStream.readFixed64());
                    break;
                case 7:
                    rVar.x(5);
                    objValueOf = Integer.valueOf(codedInputStream.readFixed32());
                    break;
                case 8:
                    rVar.x(0);
                    objValueOf = Boolean.valueOf(codedInputStream.readBool());
                    break;
                case 9:
                    rVar.x(0);
                    objValueOf = Integer.valueOf(codedInputStream.readUInt32());
                    break;
                case 10:
                    rVar.x(5);
                    objValueOf = Integer.valueOf(codedInputStream.readSFixed32());
                    break;
                case 11:
                    rVar.x(1);
                    objValueOf = Long.valueOf(codedInputStream.readSFixed64());
                    break;
                case 12:
                    rVar.x(0);
                    objValueOf = Integer.valueOf(codedInputStream.readSInt32());
                    break;
                case 13:
                    rVar.x(0);
                    objValueOf = Long.valueOf(codedInputStream.readSInt64());
                    break;
                case 14:
                    my1.k("Shouldn't reach here.");
                    return null;
                case 15:
                    objValueOf = rVar.e();
                    break;
                case 16:
                    rVar.x(2);
                    objValueOf = codedInputStream.readString();
                    break;
                case 17:
                    if (!generatedExtension.isRepeated()) {
                        Object objD2 = fieldSet.d(b2Var);
                        if (objD2 instanceof GeneratedMessageLite) {
                            ee1 ee1Var = ee1.c;
                            ee1Var.getClass();
                            br1 br1VarA = ee1Var.a(objD2.getClass());
                            if (!((GeneratedMessageLite) objD2).g()) {
                                Object objJ = br1VarA.j();
                                br1VarA.a(objJ, objD2);
                                fieldSet.g(b2Var, objJ);
                                objD2 = objJ;
                            }
                            rVar.x(3);
                            rVar.b(objD2, br1VarA, extensionRegistryLite);
                            return obj2;
                        }
                    }
                    Class<?> cls = generatedExtension.getMessageDefaultInstance().getClass();
                    rVar.x(3);
                    br1 br1VarA2 = ee1.c.a(cls);
                    objValueOf = br1VarA2.j();
                    rVar.b(objValueOf, br1VarA2, extensionRegistryLite);
                    br1VarA2.b(objValueOf);
                    break;
                case 18:
                    if (!generatedExtension.isRepeated()) {
                        Object objD3 = fieldSet.d(b2Var);
                        if (objD3 instanceof GeneratedMessageLite) {
                            ee1 ee1Var2 = ee1.c;
                            ee1Var2.getClass();
                            br1 br1VarA3 = ee1Var2.a(objD3.getClass());
                            if (!((GeneratedMessageLite) objD3).g()) {
                                Object objJ2 = br1VarA3.j();
                                br1VarA3.a(objJ2, objD3);
                                fieldSet.g(b2Var, objJ2);
                                objD3 = objJ2;
                            }
                            rVar.x(2);
                            rVar.c(objD3, br1VarA3, extensionRegistryLite);
                            return obj2;
                        }
                    }
                    objValueOf = rVar.o(generatedExtension.getMessageDefaultInstance().getClass(), extensionRegistryLite);
                    break;
            }
        } else {
            rVar.x(0);
            int int32 = codedInputStream.readInt32();
            if (b2Var.a.a(int32) == null) {
                return d3.n(obj, number, int32, obj2, q3Var);
            }
            objValueOf = Integer.valueOf(int32);
        }
        if (generatedExtension.isRepeated()) {
            fieldSet.a(b2Var, objValueOf);
            return obj2;
        }
        int i = q1.a[generatedExtension.getLiteType().ordinal()];
        if ((i == 17 || i == 18) && (objD = fieldSet.d(b2Var)) != null) {
            objValueOf = ((MessageLite) objD).toBuilder().mergeFrom((MessageLite) objValueOf).buildPartial();
        }
        fieldSet.g(b2Var, objValueOf);
        return obj2;
    }

    public void d(ki2 ki2Var, Map.Entry entry) {
        b2 b2Var = (b2) entry.getKey();
        boolean z = b2Var.d;
        WireFormat.FieldType fieldType = b2Var.c;
        boolean z2 = b2Var.e;
        int i = b2Var.b;
        if (z) {
            switch (q1.a[fieldType.ordinal()]) {
                case 1:
                    d3.q(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 2:
                    d3.u(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 3:
                    d3.x(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 4:
                    d3.F(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 5:
                    d3.w(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 6:
                    d3.t(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 7:
                    d3.s(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 8:
                    d3.o(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 9:
                    d3.E(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 10:
                    d3.z(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 11:
                    d3.A(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 12:
                    d3.B(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 13:
                    d3.C(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 14:
                    d3.w(i, (List) entry.getValue(), ki2Var, z2);
                    break;
                case 15:
                    d3.p(i, (List) entry.getValue(), ki2Var);
                    break;
                case 16:
                    d3.D(i, (List) entry.getValue(), ki2Var);
                    break;
                case 17:
                    List list = (List) entry.getValue();
                    if (list != null && !list.isEmpty()) {
                        d3.v(i, (List) entry.getValue(), ki2Var, ee1.c.a(list.get(0).getClass()));
                        break;
                    }
                    break;
                case 18:
                    List list2 = (List) entry.getValue();
                    if (list2 != null && !list2.isEmpty()) {
                        d3.y(i, (List) entry.getValue(), ki2Var, ee1.c.a(list2.get(0).getClass()));
                        break;
                    }
                    break;
            }
        }
        switch (q1.a[fieldType.ordinal()]) {
            case 1:
                ((y) ki2Var).a.writeDouble(i, ((Double) entry.getValue()).doubleValue());
                break;
            case 2:
                ((y) ki2Var).a.writeFloat(i, ((Float) entry.getValue()).floatValue());
                break;
            case 3:
                ((y) ki2Var).f(i, ((Long) entry.getValue()).longValue());
                break;
            case 4:
                ((y) ki2Var).a.writeUInt64(i, ((Long) entry.getValue()).longValue());
                break;
            case 5:
                ((y) ki2Var).e(i, ((Integer) entry.getValue()).intValue());
                break;
            case 6:
                ((y) ki2Var).c(i, ((Long) entry.getValue()).longValue());
                break;
            case 7:
                ((y) ki2Var).b(i, ((Integer) entry.getValue()).intValue());
                break;
            case 8:
                ((y) ki2Var).a.writeBool(i, ((Boolean) entry.getValue()).booleanValue());
                break;
            case 9:
                ((y) ki2Var).a.writeUInt32(i, ((Integer) entry.getValue()).intValue());
                break;
            case 10:
                ((y) ki2Var).a.writeSFixed32(i, ((Integer) entry.getValue()).intValue());
                break;
            case 11:
                ((y) ki2Var).a.writeSFixed64(i, ((Long) entry.getValue()).longValue());
                break;
            case 12:
                ((y) ki2Var).a.writeSInt32(i, ((Integer) entry.getValue()).intValue());
                break;
            case 13:
                ((y) ki2Var).a.writeSInt64(i, ((Long) entry.getValue()).longValue());
                break;
            case 14:
                ((y) ki2Var).e(i, ((Integer) entry.getValue()).intValue());
                break;
            case 15:
                ((y) ki2Var).a(i, (ByteString) entry.getValue());
                break;
            case 16:
                ((y) ki2Var).a.writeString(i, (String) entry.getValue());
                break;
            case 17:
                ((y) ki2Var).d(i, entry.getValue(), ee1.c.a(entry.getValue().getClass()));
                break;
            case 18:
                ((y) ki2Var).g(i, entry.getValue(), ee1.c.a(entry.getValue().getClass()));
                break;
        }
    }
}
