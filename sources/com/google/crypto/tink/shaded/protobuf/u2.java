package com.google.crypto.tink.shaded.protobuf;

import defpackage.ab;
import defpackage.br1;
import defpackage.ee1;
import defpackage.ki2;
import defpackage.my1;
import defpackage.xq0;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u2 implements br1 {
    public final MessageLite a;
    public final q3 b;
    public final boolean c;
    public final p1 d;

    public u2(q3 q3Var, p1 p1Var, MessageLite messageLite) {
        this.b = q3Var;
        ((r1) p1Var).getClass();
        this.c = messageLite instanceof GeneratedMessageLite.ExtendableMessage;
        this.d = p1Var;
        this.a = messageLite;
    }

    @Override // defpackage.br1
    public final void a(Object obj, Object obj2) {
        d3.l(this.b, obj, obj2);
        if (this.c) {
            ((r1) this.d).getClass();
            FieldSet<b2> fieldSet = ((GeneratedMessageLite.ExtendableMessage) obj2).extensions;
            if (fieldSet.a.isEmpty()) {
                return;
            }
            ((GeneratedMessageLite.ExtendableMessage) obj).k().e(fieldSet);
        }
    }

    @Override // defpackage.br1
    public final void b(Object obj) {
        ((r3) this.b).getClass();
        ((GeneratedMessageLite) obj).unknownFields.makeImmutable();
        ((r1) this.d).getClass();
        ((GeneratedMessageLite.ExtendableMessage) obj).extensions.makeImmutable();
    }

    @Override // defpackage.br1
    public final void c(MessageLite messageLite, ki2 ki2Var) {
        ((r1) this.d).getClass();
        Iterator<Map.Entry<T, Object>> it = ((GeneratedMessageLite.ExtendableMessage) messageLite).extensions.iterator();
        while (it.hasNext()) {
            Map.Entry entry = (Map.Entry) it.next();
            FieldSet.FieldDescriptorLite fieldDescriptorLite = (FieldSet.FieldDescriptorLite) entry.getKey();
            if (fieldDescriptorLite.f() != WireFormat.JavaType.MESSAGE || fieldDescriptorLite.a() || fieldDescriptorLite.isPacked()) {
                my1.k("Found invalid MessageSet item.");
                return;
            } else if (entry instanceof xq0) {
                ((y) ki2Var).h(fieldDescriptorLite.getNumber(), ((LazyField) ((xq0) entry).a.getValue()).toByteString());
            } else {
                ((y) ki2Var).h(fieldDescriptorLite.getNumber(), entry.getValue());
            }
        }
        ((r3) this.b).getClass();
        ((GeneratedMessageLite) messageLite).unknownFields.writeAsMessageSetTo(ki2Var);
    }

    @Override // defpackage.br1
    public final boolean d(Object obj) {
        ((r1) this.d).getClass();
        return ((GeneratedMessageLite.ExtendableMessage) obj).extensions.isInitialized();
    }

    @Override // defpackage.br1
    public final boolean e(GeneratedMessageLite generatedMessageLite, GeneratedMessageLite generatedMessageLite2) {
        r3 r3Var = (r3) this.b;
        r3Var.getClass();
        UnknownFieldSetLite unknownFieldSetLite = generatedMessageLite.unknownFields;
        r3Var.getClass();
        if (!unknownFieldSetLite.equals(generatedMessageLite2.unknownFields)) {
            return false;
        }
        if (!this.c) {
            return true;
        }
        r1 r1Var = (r1) this.d;
        r1Var.getClass();
        FieldSet<b2> fieldSet = ((GeneratedMessageLite.ExtendableMessage) generatedMessageLite).extensions;
        r1Var.getClass();
        return fieldSet.equals(((GeneratedMessageLite.ExtendableMessage) generatedMessageLite2).extensions);
    }

    @Override // defpackage.br1
    public final int f(GeneratedMessageLite generatedMessageLite) {
        ((r3) this.b).getClass();
        int iHashCode = generatedMessageLite.unknownFields.hashCode();
        if (!this.c) {
            return iHashCode;
        }
        ((r1) this.d).getClass();
        return ((GeneratedMessageLite.ExtendableMessage) generatedMessageLite).extensions.a.hashCode() + (iHashCode * 53);
    }

    @Override // defpackage.br1
    public final int g(AbstractMessageLite abstractMessageLite) {
        ((r3) this.b).getClass();
        int serializedSizeAsMessageSet = ((GeneratedMessageLite) abstractMessageLite).unknownFields.getSerializedSizeAsMessageSet();
        if (!this.c) {
            return serializedSizeAsMessageSet;
        }
        ((r1) this.d).getClass();
        return serializedSizeAsMessageSet + ((GeneratedMessageLite.ExtendableMessage) abstractMessageLite).extensions.getMessageSetSerializedSize();
    }

    @Override // defpackage.br1
    public final void h(Object obj, r rVar, ExtensionRegistryLite extensionRegistryLite) {
        q3 q3Var = this.b;
        UnknownFieldSetLite unknownFieldSetLiteA = q3Var.a(obj);
        p1 p1Var = this.d;
        ((r1) p1Var).getClass();
        FieldSet fieldSetK = ((GeneratedMessageLite.ExtendableMessage) obj).k();
        while (rVar.a() != Integer.MAX_VALUE) {
            try {
                u2 u2Var = this;
                r rVar2 = rVar;
                ExtensionRegistryLite extensionRegistryLite2 = extensionRegistryLite;
                if (!u2Var.k(rVar2, extensionRegistryLite2, p1Var, fieldSetK, q3Var, unknownFieldSetLiteA)) {
                    break;
                }
                this = u2Var;
                rVar = rVar2;
                extensionRegistryLite = extensionRegistryLite2;
            } finally {
                ((GeneratedMessageLite) obj).unknownFields = unknownFieldSetLiteA;
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:32:0x00cb  */
    /* JADX WARN: Code duplicated, block: B:35:0x00d0  */
    /* JADX WARN: Code duplicated, block: B:48:0x00d5 A[EDGE_INSN: B:48:0x00d5->B:36:0x00d5 BREAK  A[LOOP:1: B:18:0x0076->B:26:0x00a7], SYNTHETIC] */
    @Override // defpackage.br1
    public final void i(Object obj, byte[] bArr, int i, int i2, ab abVar) throws InvalidProtocolBufferException {
        GeneratedMessageLite generatedMessageLite = (GeneratedMessageLite) obj;
        UnknownFieldSetLite unknownFieldSetLiteE = generatedMessageLite.unknownFields;
        if (unknownFieldSetLiteE == UnknownFieldSetLite.getDefaultInstance()) {
            unknownFieldSetLiteE = UnknownFieldSetLite.e();
            generatedMessageLite.unknownFields = unknownFieldSetLiteE;
        }
        UnknownFieldSetLite unknownFieldSetLite = unknownFieldSetLiteE;
        FieldSet fieldSetK = ((GeneratedMessageLite.ExtendableMessage) obj).k();
        int iW = i;
        GeneratedMessageLite.GeneratedExtension generatedExtension = null;
        while (iW < i2) {
            GeneratedMessageLite.GeneratedExtension generatedExtensionFindLiteExtensionByNumber = generatedExtension;
            int iR = e.r(bArr, iW, abVar);
            int i3 = abVar.int1;
            MessageLite messageLite = this.a;
            p1 p1Var = this.d;
            int i4 = 2;
            if (i3 == 11) {
                int i5 = 0;
                ByteString byteString = null;
                while (iR < i2) {
                    iR = e.r(bArr, iR, abVar);
                    int i6 = abVar.int1;
                    int tagFieldNumber = WireFormat.getTagFieldNumber(i6);
                    int tagWireType = WireFormat.getTagWireType(i6);
                    if (tagFieldNumber != i4) {
                        if (tagFieldNumber == 3) {
                            if (generatedExtensionFindLiteExtensionByNumber != null) {
                                iR = e.e(ee1.c.a(generatedExtensionFindLiteExtensionByNumber.getMessageDefaultInstance().getClass()), bArr, iR, i2, abVar);
                                fieldSetK.g(generatedExtensionFindLiteExtensionByNumber.d, abVar.object1);
                            } else if (tagWireType == 2) {
                                iR = e.a(bArr, iR, abVar);
                                byteString = (ByteString) abVar.object1;
                            } else if (i6 == 12) {
                                break;
                            } else {
                                iR = e.w(i6, bArr, iR, i2, abVar);
                            }
                        } else {
                            if (i6 == 12) {
                                break;
                                break;
                            }
                            iR = e.w(i6, bArr, iR, i2, abVar);
                        }
                    } else if (tagWireType == 0) {
                        iR = e.r(bArr, iR, abVar);
                        i5 = abVar.int1;
                        ExtensionRegistryLite extensionRegistryLite = abVar.extensionRegistry;
                        ((r1) p1Var).getClass();
                        generatedExtensionFindLiteExtensionByNumber = extensionRegistryLite.findLiteExtensionByNumber(messageLite, i5);
                    } else {
                        if (i6 == 12) {
                            break;
                            break;
                        }
                        iR = e.w(i6, bArr, iR, i2, abVar);
                    }
                    i4 = 2;
                }
                if (byteString != null) {
                    unknownFieldSetLite.f((i5 << 3) | 2, byteString);
                }
                iW = iR;
            } else if (WireFormat.getTagWireType(i3) == 2) {
                ExtensionRegistryLite extensionRegistryLite2 = abVar.extensionRegistry;
                int tagFieldNumber2 = WireFormat.getTagFieldNumber(i3);
                ((r1) p1Var).getClass();
                generatedExtensionFindLiteExtensionByNumber = extensionRegistryLite2.findLiteExtensionByNumber(messageLite, tagFieldNumber2);
                if (generatedExtensionFindLiteExtensionByNumber != null) {
                    iW = e.e(ee1.c.a(generatedExtensionFindLiteExtensionByNumber.getMessageDefaultInstance().getClass()), bArr, iR, i2, abVar);
                    fieldSetK.g(generatedExtensionFindLiteExtensionByNumber.d, abVar.object1);
                } else {
                    iW = e.p(i3, bArr, iR, i2, unknownFieldSetLite, abVar);
                }
            } else {
                iW = e.w(i3, bArr, iR, i2, abVar);
            }
            generatedExtension = generatedExtensionFindLiteExtensionByNumber;
        }
        if (iW != i2) {
            throw InvalidProtocolBufferException.g();
        }
    }

    @Override // defpackage.br1
    public final Object j() {
        MessageLite messageLite = this.a;
        return messageLite instanceof GeneratedMessageLite ? ((GeneratedMessageLite) messageLite).i() : messageLite.newBuilderForType().buildPartial();
    }

    public final boolean k(r rVar, ExtensionRegistryLite extensionRegistryLite, p1 p1Var, FieldSet fieldSet, q3 q3Var, UnknownFieldSetLite unknownFieldSetLite) throws InvalidProtocolBufferException {
        int i = rVar.b;
        MessageLite messageLite = this.a;
        if (i != 11) {
            if (WireFormat.getTagWireType(i) != 2) {
                return rVar.y();
            }
            int tagFieldNumber = WireFormat.getTagFieldNumber(i);
            ((r1) p1Var).getClass();
            GeneratedMessageLite.GeneratedExtension generatedExtensionFindLiteExtensionByNumber = extensionRegistryLite.findLiteExtensionByNumber(messageLite, tagFieldNumber);
            if (generatedExtensionFindLiteExtensionByNumber == null) {
                return q3Var.b(0, rVar, unknownFieldSetLite);
            }
            fieldSet.g(generatedExtensionFindLiteExtensionByNumber.d, rVar.o(generatedExtensionFindLiteExtensionByNumber.getMessageDefaultInstance().getClass(), extensionRegistryLite));
            return true;
        }
        GeneratedMessageLite.GeneratedExtension generatedExtensionFindLiteExtensionByNumber2 = null;
        ByteString byteStringE = null;
        int uInt32 = 0;
        while (rVar.a() != Integer.MAX_VALUE) {
            int i2 = rVar.b;
            if (i2 == 16) {
                rVar.x(0);
                uInt32 = rVar.a.readUInt32();
                ((r1) p1Var).getClass();
                generatedExtensionFindLiteExtensionByNumber2 = extensionRegistryLite.findLiteExtensionByNumber(messageLite, uInt32);
            } else if (i2 == 26) {
                if (generatedExtensionFindLiteExtensionByNumber2 != null) {
                    ((r1) p1Var).getClass();
                    fieldSet.g(generatedExtensionFindLiteExtensionByNumber2.d, rVar.o(generatedExtensionFindLiteExtensionByNumber2.getMessageDefaultInstance().getClass(), extensionRegistryLite));
                } else {
                    byteStringE = rVar.e();
                }
            } else if (!rVar.y()) {
                break;
            }
        }
        if (rVar.b != 12) {
            throw InvalidProtocolBufferException.a();
        }
        if (byteStringE != null) {
            if (generatedExtensionFindLiteExtensionByNumber2 != null) {
                ((r1) p1Var).getClass();
                MessageLite.Builder builderNewBuilderForType = generatedExtensionFindLiteExtensionByNumber2.getMessageDefaultInstance().newBuilderForType();
                CodedInputStream codedInputStreamNewCodedInput = byteStringE.newCodedInput();
                builderNewBuilderForType.mergeFrom(codedInputStreamNewCodedInput, extensionRegistryLite);
                fieldSet.g(generatedExtensionFindLiteExtensionByNumber2.d, builderNewBuilderForType.buildPartial());
                codedInputStreamNewCodedInput.checkLastTagWas(0);
                return true;
            }
            ((r3) q3Var).getClass();
            unknownFieldSetLite.f((uInt32 << 3) | 2, byteStringE);
        }
        return true;
    }
}
