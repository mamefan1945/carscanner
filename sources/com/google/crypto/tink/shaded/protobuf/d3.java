package com.google.crypto.tink.shaded.protobuf;

import defpackage.br1;
import defpackage.ee1;
import defpackage.ki2;
import java.util.AbstractList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class d3 {
    public static final Class a;
    public static final q3 b;
    public static final r3 c;

    static {
        Class<?> cls;
        Class<?> cls2;
        ee1 ee1Var = ee1.c;
        q3 q3Var = null;
        try {
            cls = Class.forName("com.google.crypto.tink.shaded.protobuf.GeneratedMessage");
        } catch (Throwable unused) {
            cls = null;
        }
        a = cls;
        try {
            ee1 ee1Var2 = ee1.c;
            try {
                cls2 = Class.forName("com.google.crypto.tink.shaded.protobuf.UnknownFieldSetSchema");
            } catch (Throwable unused2) {
                cls2 = null;
            }
            if (cls2 != null) {
                q3Var = (q3) cls2.getConstructor(null).newInstance(null);
            }
        } catch (Throwable unused3) {
        }
        b = q3Var;
        c = new r3();
    }

    public static void A(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof o2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeSFixed64(i, ((Long) list.get(i2)).longValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeSFixed64SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeSFixed64SizeNoTag += CodedOutputStream.computeSFixed64SizeNoTag(((Long) list.get(i3)).longValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeSFixed64SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeSFixed64NoTag(((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        o2 o2Var = (o2) list;
        if (!z) {
            while (i2 < o2Var.c) {
                codedOutputStream.writeSFixed64(i, o2Var.f(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeSFixed64SizeNoTag2 = 0;
        for (int i4 = 0; i4 < o2Var.c; i4++) {
            iComputeSFixed64SizeNoTag2 += CodedOutputStream.computeSFixed64SizeNoTag(o2Var.f(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeSFixed64SizeNoTag2);
        while (i2 < o2Var.c) {
            codedOutputStream.writeSFixed64NoTag(o2Var.f(i2));
            i2++;
        }
    }

    public static void B(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeSInt32(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeSInt32SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeSInt32SizeNoTag += CodedOutputStream.computeSInt32SizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeSInt32SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeSInt32NoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeSInt32(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeSInt32SizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeSInt32SizeNoTag2 += CodedOutputStream.computeSInt32SizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeSInt32SizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeSInt32NoTag(e2Var.getInt(i2));
            i2++;
        }
    }

    public static void C(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof o2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeSInt64(i, ((Long) list.get(i2)).longValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeSInt64SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeSInt64SizeNoTag += CodedOutputStream.computeSInt64SizeNoTag(((Long) list.get(i3)).longValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeSInt64SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeSInt64NoTag(((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        o2 o2Var = (o2) list;
        if (!z) {
            while (i2 < o2Var.c) {
                codedOutputStream.writeSInt64(i, o2Var.f(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeSInt64SizeNoTag2 = 0;
        for (int i4 = 0; i4 < o2Var.c; i4++) {
            iComputeSInt64SizeNoTag2 += CodedOutputStream.computeSInt64SizeNoTag(o2Var.f(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeSInt64SizeNoTag2);
        while (i2 < o2Var.c) {
            codedOutputStream.writeSInt64NoTag(o2Var.f(i2));
            i2++;
        }
    }

    public static void D(int i, List list, ki2 ki2Var) {
        if (list == null || list.isEmpty()) {
            return;
        }
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!(list instanceof LazyStringList)) {
            while (i2 < list.size()) {
                codedOutputStream.writeString(i, (String) list.get(i2));
                i2++;
            }
            return;
        }
        LazyStringList lazyStringList = (LazyStringList) list;
        while (i2 < list.size()) {
            Object raw = lazyStringList.getRaw(i2);
            if (raw instanceof String) {
                codedOutputStream.writeString(i, (String) raw);
            } else {
                codedOutputStream.writeBytes(i, (ByteString) raw);
            }
            i2++;
        }
    }

    public static void E(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeUInt32(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeUInt32SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeUInt32SizeNoTag += CodedOutputStream.computeUInt32SizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeUInt32SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeUInt32NoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeUInt32(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeUInt32SizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeUInt32SizeNoTag2 += CodedOutputStream.computeUInt32SizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeUInt32SizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeUInt32NoTag(e2Var.getInt(i2));
            i2++;
        }
    }

    public static void F(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof o2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeUInt64(i, ((Long) list.get(i2)).longValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeUInt64SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeUInt64SizeNoTag += CodedOutputStream.computeUInt64SizeNoTag(((Long) list.get(i3)).longValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeUInt64SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeUInt64NoTag(((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        o2 o2Var = (o2) list;
        if (!z) {
            while (i2 < o2Var.c) {
                codedOutputStream.writeUInt64(i, o2Var.f(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeUInt64SizeNoTag2 = 0;
        for (int i4 = 0; i4 < o2Var.c; i4++) {
            iComputeUInt64SizeNoTag2 += CodedOutputStream.computeUInt64SizeNoTag(o2Var.f(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeUInt64SizeNoTag2);
        while (i2 < o2Var.c) {
            codedOutputStream.writeUInt64NoTag(o2Var.f(i2));
            i2++;
        }
    }

    public static int a(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof e2)) {
            int iComputeEnumSizeNoTag = 0;
            while (i < size) {
                iComputeEnumSizeNoTag += CodedOutputStream.computeEnumSizeNoTag(((Integer) list.get(i)).intValue());
                i++;
            }
            return iComputeEnumSizeNoTag;
        }
        e2 e2Var = (e2) list;
        int iComputeEnumSizeNoTag2 = 0;
        while (i < size) {
            iComputeEnumSizeNoTag2 += CodedOutputStream.computeEnumSizeNoTag(e2Var.getInt(i));
            i++;
        }
        return iComputeEnumSizeNoTag2;
    }

    public static int b(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return CodedOutputStream.computeFixed32Size(i, 0) * size;
    }

    public static int c(int i, List list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return CodedOutputStream.computeFixed64Size(i, 0L) * size;
    }

    public static int d(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof e2)) {
            int iComputeInt32SizeNoTag = 0;
            while (i < size) {
                iComputeInt32SizeNoTag += CodedOutputStream.computeInt32SizeNoTag(((Integer) list.get(i)).intValue());
                i++;
            }
            return iComputeInt32SizeNoTag;
        }
        e2 e2Var = (e2) list;
        int iComputeInt32SizeNoTag2 = 0;
        while (i < size) {
            iComputeInt32SizeNoTag2 += CodedOutputStream.computeInt32SizeNoTag(e2Var.getInt(i));
            i++;
        }
        return iComputeInt32SizeNoTag2;
    }

    public static int e(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof o2)) {
            int iComputeInt64SizeNoTag = 0;
            while (i < size) {
                iComputeInt64SizeNoTag += CodedOutputStream.computeInt64SizeNoTag(((Long) list.get(i)).longValue());
                i++;
            }
            return iComputeInt64SizeNoTag;
        }
        o2 o2Var = (o2) list;
        int iComputeInt64SizeNoTag2 = 0;
        while (i < size) {
            iComputeInt64SizeNoTag2 += CodedOutputStream.computeInt64SizeNoTag(o2Var.f(i));
            i++;
        }
        return iComputeInt64SizeNoTag2;
    }

    public static int f(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof e2)) {
            int iComputeSInt32SizeNoTag = 0;
            while (i < size) {
                iComputeSInt32SizeNoTag += CodedOutputStream.computeSInt32SizeNoTag(((Integer) list.get(i)).intValue());
                i++;
            }
            return iComputeSInt32SizeNoTag;
        }
        e2 e2Var = (e2) list;
        int iComputeSInt32SizeNoTag2 = 0;
        while (i < size) {
            iComputeSInt32SizeNoTag2 += CodedOutputStream.computeSInt32SizeNoTag(e2Var.getInt(i));
            i++;
        }
        return iComputeSInt32SizeNoTag2;
    }

    public static int g(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof o2)) {
            int iComputeSInt64SizeNoTag = 0;
            while (i < size) {
                iComputeSInt64SizeNoTag += CodedOutputStream.computeSInt64SizeNoTag(((Long) list.get(i)).longValue());
                i++;
            }
            return iComputeSInt64SizeNoTag;
        }
        o2 o2Var = (o2) list;
        int iComputeSInt64SizeNoTag2 = 0;
        while (i < size) {
            iComputeSInt64SizeNoTag2 += CodedOutputStream.computeSInt64SizeNoTag(o2Var.f(i));
            i++;
        }
        return iComputeSInt64SizeNoTag2;
    }

    public static int h(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof e2)) {
            int iComputeUInt32SizeNoTag = 0;
            while (i < size) {
                iComputeUInt32SizeNoTag += CodedOutputStream.computeUInt32SizeNoTag(((Integer) list.get(i)).intValue());
                i++;
            }
            return iComputeUInt32SizeNoTag;
        }
        e2 e2Var = (e2) list;
        int iComputeUInt32SizeNoTag2 = 0;
        while (i < size) {
            iComputeUInt32SizeNoTag2 += CodedOutputStream.computeUInt32SizeNoTag(e2Var.getInt(i));
            i++;
        }
        return iComputeUInt32SizeNoTag2;
    }

    public static int i(List list) {
        int size = list.size();
        int i = 0;
        if (size == 0) {
            return 0;
        }
        if (!(list instanceof o2)) {
            int iComputeUInt64SizeNoTag = 0;
            while (i < size) {
                iComputeUInt64SizeNoTag += CodedOutputStream.computeUInt64SizeNoTag(((Long) list.get(i)).longValue());
                i++;
            }
            return iComputeUInt64SizeNoTag;
        }
        o2 o2Var = (o2) list;
        int iComputeUInt64SizeNoTag2 = 0;
        while (i < size) {
            iComputeUInt64SizeNoTag2 += CodedOutputStream.computeUInt64SizeNoTag(o2Var.f(i));
            i++;
        }
        return iComputeUInt64SizeNoTag2;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static Object j(Object obj, int i, Internal.ProtobufList protobufList, Internal.EnumVerifier enumVerifier, Object obj2, q3 q3Var) {
        if (enumVerifier == null) {
            return obj2;
        }
        if (!defpackage.b2.A(protobufList)) {
            Iterator<E> it = protobufList.iterator();
            while (it.hasNext()) {
                int iIntValue = ((Integer) it.next()).intValue();
                if (!enumVerifier.a(iIntValue)) {
                    obj2 = n(obj, i, iIntValue, obj2, q3Var);
                    it.remove();
                }
            }
            return obj2;
        }
        int size = protobufList.size();
        int i2 = 0;
        for (int i3 = 0; i3 < size; i3++) {
            Integer num = (Integer) protobufList.get(i3);
            int iIntValue2 = num.intValue();
            if (enumVerifier.a(iIntValue2)) {
                if (i3 != i2) {
                    protobufList.set(i2, num);
                }
                i2++;
            } else {
                obj2 = n(obj, i, iIntValue2, obj2, q3Var);
            }
        }
        if (i2 != size) {
            protobufList.subList(i2, size).clear();
        }
        return obj2;
    }

    public static Object k(Object obj, int i, AbstractList abstractList, Internal.EnumLiteMap enumLiteMap, Object obj2, q3 q3Var) {
        if (enumLiteMap == null) {
            return obj2;
        }
        int size = abstractList.size();
        int i2 = 0;
        for (int i3 = 0; i3 < size; i3++) {
            Integer num = (Integer) abstractList.get(i3);
            int iIntValue = num.intValue();
            if (enumLiteMap.a(iIntValue) != null) {
                if (i3 != i2) {
                    abstractList.set(i2, num);
                }
                i2++;
            } else {
                obj2 = n(obj, i, iIntValue, obj2, q3Var);
            }
        }
        if (i2 != size) {
            abstractList.subList(i2, size).clear();
        }
        return obj2;
    }

    public static void l(q3 q3Var, Object obj, Object obj2) {
        ((r3) q3Var).getClass();
        GeneratedMessageLite generatedMessageLite = (GeneratedMessageLite) obj;
        UnknownFieldSetLite unknownFieldSetLiteD = generatedMessageLite.unknownFields;
        UnknownFieldSetLite unknownFieldSetLite = ((GeneratedMessageLite) obj2).unknownFields;
        if (!UnknownFieldSetLite.getDefaultInstance().equals(unknownFieldSetLite)) {
            if (UnknownFieldSetLite.getDefaultInstance().equals(unknownFieldSetLiteD)) {
                unknownFieldSetLiteD = UnknownFieldSetLite.d(unknownFieldSetLiteD, unknownFieldSetLite);
            } else {
                unknownFieldSetLiteD.getClass();
                if (!unknownFieldSetLite.equals(UnknownFieldSetLite.getDefaultInstance())) {
                    unknownFieldSetLiteD.a();
                    int i = unknownFieldSetLiteD.a + unknownFieldSetLite.a;
                    unknownFieldSetLiteD.b(i);
                    System.arraycopy(unknownFieldSetLite.b, 0, unknownFieldSetLiteD.b, unknownFieldSetLiteD.a, unknownFieldSetLite.a);
                    System.arraycopy(unknownFieldSetLite.c, 0, unknownFieldSetLiteD.c, unknownFieldSetLiteD.a, unknownFieldSetLite.a);
                    unknownFieldSetLiteD.a = i;
                }
            }
        }
        generatedMessageLite.unknownFields = unknownFieldSetLiteD;
    }

    public static boolean m(Object obj, Object obj2) {
        if (obj != obj2) {
            return obj != null && obj.equals(obj2);
        }
        return true;
    }

    public static Object n(Object obj, int i, int i2, Object obj2, q3 q3Var) {
        if (obj2 == null) {
            obj2 = q3Var.a(obj);
        }
        ((r3) q3Var).getClass();
        ((UnknownFieldSetLite) obj2).f(i << 3, Long.valueOf(i2));
        return obj2;
    }

    public static void o(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof g;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeBool(i, ((Boolean) list.get(i2)).booleanValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeBoolSizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeBoolSizeNoTag += CodedOutputStream.computeBoolSizeNoTag(((Boolean) list.get(i3)).booleanValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeBoolSizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeBoolNoTag(((Boolean) list.get(i2)).booleanValue());
                i2++;
            }
            return;
        }
        g gVar = (g) list;
        if (!z) {
            while (i2 < gVar.c) {
                gVar.e(i2);
                codedOutputStream.writeBool(i, gVar.b[i2]);
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeBoolSizeNoTag2 = 0;
        for (int i4 = 0; i4 < gVar.c; i4++) {
            gVar.e(i4);
            iComputeBoolSizeNoTag2 += CodedOutputStream.computeBoolSizeNoTag(gVar.b[i4]);
        }
        codedOutputStream.writeUInt32NoTag(iComputeBoolSizeNoTag2);
        while (i2 < gVar.c) {
            gVar.e(i2);
            codedOutputStream.writeBoolNoTag(gVar.b[i2]);
            i2++;
        }
    }

    public static void p(int i, List list, ki2 ki2Var) {
        if (list == null || list.isEmpty()) {
            return;
        }
        y yVar = (y) ki2Var;
        yVar.getClass();
        for (int i2 = 0; i2 < list.size(); i2++) {
            yVar.a.writeBytes(i, (ByteString) list.get(i2));
        }
    }

    public static void q(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof j1;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeDouble(i, ((Double) list.get(i2)).doubleValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeDoubleSizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeDoubleSizeNoTag += CodedOutputStream.computeDoubleSizeNoTag(((Double) list.get(i3)).doubleValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeDoubleSizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeDoubleNoTag(((Double) list.get(i2)).doubleValue());
                i2++;
            }
            return;
        }
        j1 j1Var = (j1) list;
        if (!z) {
            while (i2 < j1Var.c) {
                j1Var.e(i2);
                codedOutputStream.writeDouble(i, j1Var.b[i2]);
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeDoubleSizeNoTag2 = 0;
        for (int i4 = 0; i4 < j1Var.c; i4++) {
            j1Var.e(i4);
            iComputeDoubleSizeNoTag2 += CodedOutputStream.computeDoubleSizeNoTag(j1Var.b[i4]);
        }
        codedOutputStream.writeUInt32NoTag(iComputeDoubleSizeNoTag2);
        while (i2 < j1Var.c) {
            j1Var.e(i2);
            codedOutputStream.writeDoubleNoTag(j1Var.b[i2]);
            i2++;
        }
    }

    public static void r(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeEnum(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeEnumSizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeEnumSizeNoTag += CodedOutputStream.computeEnumSizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeEnumSizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeEnumNoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeEnum(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeEnumSizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeEnumSizeNoTag2 += CodedOutputStream.computeEnumSizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeEnumSizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeEnumNoTag(e2Var.getInt(i2));
            i2++;
        }
    }

    public static void s(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeFixed32(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeFixed32SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeFixed32SizeNoTag += CodedOutputStream.computeFixed32SizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeFixed32SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeFixed32NoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeFixed32(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeFixed32SizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeFixed32SizeNoTag2 += CodedOutputStream.computeFixed32SizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeFixed32SizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeFixed32NoTag(e2Var.getInt(i2));
            i2++;
        }
    }

    public static void t(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof o2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeFixed64(i, ((Long) list.get(i2)).longValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeFixed64SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeFixed64SizeNoTag += CodedOutputStream.computeFixed64SizeNoTag(((Long) list.get(i3)).longValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeFixed64SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeFixed64NoTag(((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        o2 o2Var = (o2) list;
        if (!z) {
            while (i2 < o2Var.c) {
                codedOutputStream.writeFixed64(i, o2Var.f(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeFixed64SizeNoTag2 = 0;
        for (int i4 = 0; i4 < o2Var.c; i4++) {
            iComputeFixed64SizeNoTag2 += CodedOutputStream.computeFixed64SizeNoTag(o2Var.f(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeFixed64SizeNoTag2);
        while (i2 < o2Var.c) {
            codedOutputStream.writeFixed64NoTag(o2Var.f(i2));
            i2++;
        }
    }

    public static void u(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof y1;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeFloat(i, ((Float) list.get(i2)).floatValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeFloatSizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeFloatSizeNoTag += CodedOutputStream.computeFloatSizeNoTag(((Float) list.get(i3)).floatValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeFloatSizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeFloatNoTag(((Float) list.get(i2)).floatValue());
                i2++;
            }
            return;
        }
        y1 y1Var = (y1) list;
        if (!z) {
            while (i2 < y1Var.c) {
                y1Var.e(i2);
                codedOutputStream.writeFloat(i, y1Var.b[i2]);
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeFloatSizeNoTag2 = 0;
        for (int i4 = 0; i4 < y1Var.c; i4++) {
            y1Var.e(i4);
            iComputeFloatSizeNoTag2 += CodedOutputStream.computeFloatSizeNoTag(y1Var.b[i4]);
        }
        codedOutputStream.writeUInt32NoTag(iComputeFloatSizeNoTag2);
        while (i2 < y1Var.c) {
            y1Var.e(i2);
            codedOutputStream.writeFloatNoTag(y1Var.b[i2]);
            i2++;
        }
    }

    public static void v(int i, List list, ki2 ki2Var, br1 br1Var) {
        if (list == null || list.isEmpty()) {
            return;
        }
        y yVar = (y) ki2Var;
        yVar.getClass();
        for (int i2 = 0; i2 < list.size(); i2++) {
            yVar.d(i, list.get(i2), br1Var);
        }
    }

    public static void w(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeInt32(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeInt32SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeInt32SizeNoTag += CodedOutputStream.computeInt32SizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeInt32SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeInt32NoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeInt32(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeInt32SizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeInt32SizeNoTag2 += CodedOutputStream.computeInt32SizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeInt32SizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeInt32NoTag(e2Var.getInt(i2));
            i2++;
        }
    }

    public static void x(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof o2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeInt64(i, ((Long) list.get(i2)).longValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeInt64SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeInt64SizeNoTag += CodedOutputStream.computeInt64SizeNoTag(((Long) list.get(i3)).longValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeInt64SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeInt64NoTag(((Long) list.get(i2)).longValue());
                i2++;
            }
            return;
        }
        o2 o2Var = (o2) list;
        if (!z) {
            while (i2 < o2Var.c) {
                codedOutputStream.writeInt64(i, o2Var.f(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeInt64SizeNoTag2 = 0;
        for (int i4 = 0; i4 < o2Var.c; i4++) {
            iComputeInt64SizeNoTag2 += CodedOutputStream.computeInt64SizeNoTag(o2Var.f(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeInt64SizeNoTag2);
        while (i2 < o2Var.c) {
            codedOutputStream.writeInt64NoTag(o2Var.f(i2));
            i2++;
        }
    }

    public static void y(int i, List list, ki2 ki2Var, br1 br1Var) {
        if (list == null || list.isEmpty()) {
            return;
        }
        y yVar = (y) ki2Var;
        yVar.getClass();
        for (int i2 = 0; i2 < list.size(); i2++) {
            yVar.g(i, list.get(i2), br1Var);
        }
    }

    public static void z(int i, List list, ki2 ki2Var, boolean z) {
        if (list == null || list.isEmpty()) {
            return;
        }
        boolean z2 = list instanceof e2;
        CodedOutputStream codedOutputStream = ((y) ki2Var).a;
        int i2 = 0;
        if (!z2) {
            if (!z) {
                while (i2 < list.size()) {
                    codedOutputStream.writeSFixed32(i, ((Integer) list.get(i2)).intValue());
                    i2++;
                }
                return;
            }
            codedOutputStream.writeTag(i, 2);
            int iComputeSFixed32SizeNoTag = 0;
            for (int i3 = 0; i3 < list.size(); i3++) {
                iComputeSFixed32SizeNoTag += CodedOutputStream.computeSFixed32SizeNoTag(((Integer) list.get(i3)).intValue());
            }
            codedOutputStream.writeUInt32NoTag(iComputeSFixed32SizeNoTag);
            while (i2 < list.size()) {
                codedOutputStream.writeSFixed32NoTag(((Integer) list.get(i2)).intValue());
                i2++;
            }
            return;
        }
        e2 e2Var = (e2) list;
        if (!z) {
            while (i2 < e2Var.c) {
                codedOutputStream.writeSFixed32(i, e2Var.getInt(i2));
                i2++;
            }
            return;
        }
        codedOutputStream.writeTag(i, 2);
        int iComputeSFixed32SizeNoTag2 = 0;
        for (int i4 = 0; i4 < e2Var.c; i4++) {
            iComputeSFixed32SizeNoTag2 += CodedOutputStream.computeSFixed32SizeNoTag(e2Var.getInt(i4));
        }
        codedOutputStream.writeUInt32NoTag(iComputeSFixed32SizeNoTag2);
        while (i2 < e2Var.c) {
            codedOutputStream.writeSFixed32NoTag(e2Var.getInt(i2));
            i2++;
        }
    }
}
