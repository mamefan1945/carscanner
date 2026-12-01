package com.google.crypto.tink.shaded.protobuf;

import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import defpackage.kq0;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DescriptorProtos {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface DescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface EnumDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface EnumOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<EnumOptions, EnumOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface EnumValueDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface EnumValueOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<EnumValueOptions, EnumValueOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ExtensionRangeOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<ExtensionRangeOptions, ExtensionRangeOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FeatureSetDefaultsOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FeatureSetOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<FeatureSet, FeatureSet.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FieldDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FieldOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<FieldOptions, FieldOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FileDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FileDescriptorSetOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface FileOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<FileOptions, FileOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface GeneratedCodeInfoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface MessageOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<MessageOptions, MessageOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface MethodDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface MethodOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<MethodOptions, MethodOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OneofDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OneofOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<OneofOptions, OneofOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ServiceDescriptorProtoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ServiceOptionsOrBuilder extends GeneratedMessageLite.ExtendableMessageOrBuilder<ServiceOptions, ServiceOptions.Builder> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface SourceCodeInfoOrBuilder extends MessageLiteOrBuilder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface UninterpretedOptionOrBuilder extends MessageLiteOrBuilder {
    }

    private DescriptorProtos() {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class DescriptorProto extends GeneratedMessageLite<DescriptorProto, Builder> implements DescriptorProtoOrBuilder {
        private static final DescriptorProto DEFAULT_INSTANCE;
        public static final int ENUM_TYPE_FIELD_NUMBER = 4;
        public static final int EXTENSION_FIELD_NUMBER = 6;
        public static final int EXTENSION_RANGE_FIELD_NUMBER = 5;
        public static final int FIELD_FIELD_NUMBER = 2;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int NESTED_TYPE_FIELD_NUMBER = 3;
        public static final int ONEOF_DECL_FIELD_NUMBER = 8;
        public static final int OPTIONS_FIELD_NUMBER = 7;
        private static volatile Parser<DescriptorProto> PARSER = null;
        public static final int RESERVED_NAME_FIELD_NUMBER = 10;
        public static final int RESERVED_RANGE_FIELD_NUMBER = 9;
        private int bitField0_;
        private MessageOptions options_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private Internal.ProtobufList<FieldDescriptorProto> field_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<FieldDescriptorProto> extension_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<DescriptorProto> nestedType_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<EnumDescriptorProto> enumType_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<ExtensionRange> extensionRange_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<OneofDescriptorProto> oneofDecl_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<ReservedRange> reservedRange_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<String> reservedName_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface ExtensionRangeOrBuilder extends MessageLiteOrBuilder {
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface ReservedRangeOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            DescriptorProto descriptorProto = new DescriptorProto();
            DEFAULT_INSTANCE = descriptorProto;
            GeneratedMessageLite.registerDefaultInstance(DescriptorProto.class, descriptorProto);
        }

        private DescriptorProto() {
        }

        public static DescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static DescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (DescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static DescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<DescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            W();
            this.field_.add(fieldDescriptorProto);
        }

        public final void B(int i, DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            X();
            this.nestedType_.add(i, descriptorProto);
        }

        public final void C(DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            X();
            this.nestedType_.add(descriptorProto);
        }

        public final void D(int i, OneofDescriptorProto oneofDescriptorProto) {
            oneofDescriptorProto.getClass();
            Y();
            this.oneofDecl_.add(i, oneofDescriptorProto);
        }

        public final void E(OneofDescriptorProto oneofDescriptorProto) {
            oneofDescriptorProto.getClass();
            Y();
            this.oneofDecl_.add(oneofDescriptorProto);
        }

        public final void F(String str) {
            str.getClass();
            Z();
            this.reservedName_.add(str);
        }

        public final void G(ByteString byteString) {
            Z();
            this.reservedName_.add(byteString.toStringUtf8());
        }

        public final void H(int i, ReservedRange reservedRange) {
            reservedRange.getClass();
            a0();
            this.reservedRange_.add(i, reservedRange);
        }

        public final void I(ReservedRange reservedRange) {
            reservedRange.getClass();
            a0();
            this.reservedRange_.add(reservedRange);
        }

        public final void J() {
            this.enumType_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void K() {
            this.extension_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void L() {
            this.extensionRange_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void M() {
            this.field_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void N() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void O() {
            this.nestedType_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void P() {
            this.oneofDecl_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void Q() {
            this.options_ = null;
            this.bitField0_ &= -3;
        }

        public final void R() {
            this.reservedName_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void S() {
            this.reservedRange_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void T() {
            Internal.ProtobufList<EnumDescriptorProto> protobufList = this.enumType_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.enumType_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void U() {
            Internal.ProtobufList<FieldDescriptorProto> protobufList = this.extension_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.extension_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void V() {
            Internal.ProtobufList<ExtensionRange> protobufList = this.extensionRange_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.extensionRange_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void W() {
            Internal.ProtobufList<FieldDescriptorProto> protobufList = this.field_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.field_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void X() {
            Internal.ProtobufList<DescriptorProto> protobufList = this.nestedType_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.nestedType_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void Y() {
            Internal.ProtobufList<OneofDescriptorProto> protobufList = this.oneofDecl_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.oneofDecl_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void Z() {
            Internal.ProtobufList<String> protobufList = this.reservedName_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.reservedName_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void a0() {
            Internal.ProtobufList<ReservedRange> protobufList = this.reservedRange_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.reservedRange_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void b0(MessageOptions messageOptions) {
            messageOptions.getClass();
            MessageOptions messageOptions2 = this.options_;
            if (messageOptions2 == null || messageOptions2 == MessageOptions.getDefaultInstance()) {
                this.options_ = messageOptions;
            } else {
                this.options_ = ((MessageOptions.Builder) MessageOptions.newBuilder(this.options_).mergeFrom(messageOptions)).buildPartial();
            }
            this.bitField0_ |= 2;
        }

        public final void c0(int i) {
            T();
            this.enumType_.remove(i);
        }

        public final void d0(int i) {
            U();
            this.extension_.remove(i);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new DescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\n\u0000\u0001\u0001\n\n\u0000\b\u0007\u0001ဈ\u0000\u0002Л\u0003Л\u0004Л\u0005Л\u0006Л\u0007ᐉ\u0001\bЛ\t\u001b\n\u001a", new Object[]{"bitField0_", "name_", "field_", FieldDescriptorProto.class, "nestedType_", DescriptorProto.class, "enumType_", EnumDescriptorProto.class, "extensionRange_", ExtensionRange.class, "extension_", FieldDescriptorProto.class, "options_", "oneofDecl_", OneofDescriptorProto.class, "reservedRange_", ReservedRange.class, "reservedName_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<DescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (DescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public final void e0(int i) {
            V();
            this.extensionRange_.remove(i);
        }

        public final void f0(int i) {
            W();
            this.field_.remove(i);
        }

        public final void g0(int i) {
            X();
            this.nestedType_.remove(i);
        }

        public EnumDescriptorProto getEnumType(int i) {
            return this.enumType_.get(i);
        }

        public int getEnumTypeCount() {
            return this.enumType_.size();
        }

        public List<EnumDescriptorProto> getEnumTypeList() {
            return this.enumType_;
        }

        public EnumDescriptorProtoOrBuilder getEnumTypeOrBuilder(int i) {
            return this.enumType_.get(i);
        }

        public List<? extends EnumDescriptorProtoOrBuilder> getEnumTypeOrBuilderList() {
            return this.enumType_;
        }

        public FieldDescriptorProto getExtension(int i) {
            return this.extension_.get(i);
        }

        public int getExtensionCount() {
            return this.extension_.size();
        }

        public List<FieldDescriptorProto> getExtensionList() {
            return this.extension_;
        }

        public FieldDescriptorProtoOrBuilder getExtensionOrBuilder(int i) {
            return this.extension_.get(i);
        }

        public List<? extends FieldDescriptorProtoOrBuilder> getExtensionOrBuilderList() {
            return this.extension_;
        }

        public ExtensionRange getExtensionRange(int i) {
            return this.extensionRange_.get(i);
        }

        public int getExtensionRangeCount() {
            return this.extensionRange_.size();
        }

        public List<ExtensionRange> getExtensionRangeList() {
            return this.extensionRange_;
        }

        public ExtensionRangeOrBuilder getExtensionRangeOrBuilder(int i) {
            return this.extensionRange_.get(i);
        }

        public List<? extends ExtensionRangeOrBuilder> getExtensionRangeOrBuilderList() {
            return this.extensionRange_;
        }

        public FieldDescriptorProto getField(int i) {
            return this.field_.get(i);
        }

        public int getFieldCount() {
            return this.field_.size();
        }

        public List<FieldDescriptorProto> getFieldList() {
            return this.field_;
        }

        public FieldDescriptorProtoOrBuilder getFieldOrBuilder(int i) {
            return this.field_.get(i);
        }

        public List<? extends FieldDescriptorProtoOrBuilder> getFieldOrBuilderList() {
            return this.field_;
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public DescriptorProto getNestedType(int i) {
            return this.nestedType_.get(i);
        }

        public int getNestedTypeCount() {
            return this.nestedType_.size();
        }

        public List<DescriptorProto> getNestedTypeList() {
            return this.nestedType_;
        }

        public DescriptorProtoOrBuilder getNestedTypeOrBuilder(int i) {
            return this.nestedType_.get(i);
        }

        public List<? extends DescriptorProtoOrBuilder> getNestedTypeOrBuilderList() {
            return this.nestedType_;
        }

        public OneofDescriptorProto getOneofDecl(int i) {
            return this.oneofDecl_.get(i);
        }

        public int getOneofDeclCount() {
            return this.oneofDecl_.size();
        }

        public List<OneofDescriptorProto> getOneofDeclList() {
            return this.oneofDecl_;
        }

        public OneofDescriptorProtoOrBuilder getOneofDeclOrBuilder(int i) {
            return this.oneofDecl_.get(i);
        }

        public List<? extends OneofDescriptorProtoOrBuilder> getOneofDeclOrBuilderList() {
            return this.oneofDecl_;
        }

        public MessageOptions getOptions() {
            MessageOptions messageOptions = this.options_;
            return messageOptions == null ? MessageOptions.getDefaultInstance() : messageOptions;
        }

        public String getReservedName(int i) {
            return this.reservedName_.get(i);
        }

        public ByteString getReservedNameBytes(int i) {
            return ByteString.copyFromUtf8(this.reservedName_.get(i));
        }

        public int getReservedNameCount() {
            return this.reservedName_.size();
        }

        public List<String> getReservedNameList() {
            return this.reservedName_;
        }

        public ReservedRange getReservedRange(int i) {
            return this.reservedRange_.get(i);
        }

        public int getReservedRangeCount() {
            return this.reservedRange_.size();
        }

        public List<ReservedRange> getReservedRangeList() {
            return this.reservedRange_;
        }

        public ReservedRangeOrBuilder getReservedRangeOrBuilder(int i) {
            return this.reservedRange_.get(i);
        }

        public List<? extends ReservedRangeOrBuilder> getReservedRangeOrBuilderList() {
            return this.reservedRange_;
        }

        public final void h0(int i) {
            Y();
            this.oneofDecl_.remove(i);
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void i0(int i) {
            a0();
            this.reservedRange_.remove(i);
        }

        public final void j0(int i, EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            T();
            this.enumType_.set(i, enumDescriptorProto);
        }

        public final void k0(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            U();
            this.extension_.set(i, fieldDescriptorProto);
        }

        public final void l(Iterable iterable) {
            T();
            AbstractMessageLite.addAll(iterable, this.enumType_);
        }

        public final void l0(int i, ExtensionRange extensionRange) {
            extensionRange.getClass();
            V();
            this.extensionRange_.set(i, extensionRange);
        }

        public final void m(Iterable iterable) {
            U();
            AbstractMessageLite.addAll(iterable, this.extension_);
        }

        public final void m0(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            W();
            this.field_.set(i, fieldDescriptorProto);
        }

        public final void n(Iterable iterable) {
            V();
            AbstractMessageLite.addAll(iterable, this.extensionRange_);
        }

        public final void n0(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void o(Iterable iterable) {
            W();
            AbstractMessageLite.addAll(iterable, this.field_);
        }

        public final void o0(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void p(Iterable iterable) {
            X();
            AbstractMessageLite.addAll(iterable, this.nestedType_);
        }

        public final void p0(int i, DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            X();
            this.nestedType_.set(i, descriptorProto);
        }

        public final void q(Iterable iterable) {
            Y();
            AbstractMessageLite.addAll(iterable, this.oneofDecl_);
        }

        public final void q0(int i, OneofDescriptorProto oneofDescriptorProto) {
            oneofDescriptorProto.getClass();
            Y();
            this.oneofDecl_.set(i, oneofDescriptorProto);
        }

        public final void r(Iterable iterable) {
            Z();
            AbstractMessageLite.addAll(iterable, this.reservedName_);
        }

        public final void r0(MessageOptions messageOptions) {
            messageOptions.getClass();
            this.options_ = messageOptions;
            this.bitField0_ |= 2;
        }

        public final void s(Iterable iterable) {
            a0();
            AbstractMessageLite.addAll(iterable, this.reservedRange_);
        }

        public final void s0(int i, String str) {
            str.getClass();
            Z();
            this.reservedName_.set(i, str);
        }

        public final void t(int i, EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            T();
            this.enumType_.add(i, enumDescriptorProto);
        }

        public final void t0(int i, ReservedRange reservedRange) {
            reservedRange.getClass();
            a0();
            this.reservedRange_.set(i, reservedRange);
        }

        public final void u(EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            T();
            this.enumType_.add(enumDescriptorProto);
        }

        public final void v(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            U();
            this.extension_.add(i, fieldDescriptorProto);
        }

        public final void w(FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            U();
            this.extension_.add(fieldDescriptorProto);
        }

        public final void x(int i, ExtensionRange extensionRange) {
            extensionRange.getClass();
            V();
            this.extensionRange_.add(i, extensionRange);
        }

        public final void y(ExtensionRange extensionRange) {
            extensionRange.getClass();
            V();
            this.extensionRange_.add(extensionRange);
        }

        public final void z(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            W();
            this.field_.add(i, fieldDescriptorProto);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class ExtensionRange extends GeneratedMessageLite<ExtensionRange, Builder> implements ExtensionRangeOrBuilder {
            private static final ExtensionRange DEFAULT_INSTANCE;
            public static final int END_FIELD_NUMBER = 2;
            public static final int OPTIONS_FIELD_NUMBER = 3;
            private static volatile Parser<ExtensionRange> PARSER = null;
            public static final int START_FIELD_NUMBER = 1;
            private int bitField0_;
            private int end_;
            private byte memoizedIsInitialized = 2;
            private ExtensionRangeOptions options_;
            private int start_;

            static {
                ExtensionRange extensionRange = new ExtensionRange();
                DEFAULT_INSTANCE = extensionRange;
                GeneratedMessageLite.registerDefaultInstance(ExtensionRange.class, extensionRange);
            }

            private ExtensionRange() {
            }

            public static ExtensionRange getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static ExtensionRange parseDelimitedFrom(InputStream inputStream) {
                return (ExtensionRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static ExtensionRange parseFrom(ByteBuffer byteBuffer) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<ExtensionRange> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = 0;
                switch (z.a[methodToInvoke.ordinal()]) {
                    case 1:
                        return new ExtensionRange();
                    case 2:
                        return new Builder(i);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0001\u0001င\u0000\u0002င\u0001\u0003ᐉ\u0002", new Object[]{"bitField0_", "start_", "end_", "options_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<ExtensionRange> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (ExtensionRange.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return Byte.valueOf(this.memoizedIsInitialized);
                    case 7:
                        this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                        return null;
                    default:
                        kq0.g();
                        return null;
                }
            }

            public int getEnd() {
                return this.end_;
            }

            public ExtensionRangeOptions getOptions() {
                ExtensionRangeOptions extensionRangeOptions = this.options_;
                return extensionRangeOptions == null ? ExtensionRangeOptions.getDefaultInstance() : extensionRangeOptions;
            }

            public int getStart() {
                return this.start_;
            }

            public boolean hasEnd() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasOptions() {
                return (this.bitField0_ & 4) != 0;
            }

            public boolean hasStart() {
                return (this.bitField0_ & 1) != 0;
            }

            public final void l() {
                this.bitField0_ &= -3;
                this.end_ = 0;
            }

            public final void m() {
                this.options_ = null;
                this.bitField0_ &= -5;
            }

            public final void n() {
                this.bitField0_ &= -2;
                this.start_ = 0;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public final void o(ExtensionRangeOptions extensionRangeOptions) {
                extensionRangeOptions.getClass();
                ExtensionRangeOptions extensionRangeOptions2 = this.options_;
                if (extensionRangeOptions2 == null || extensionRangeOptions2 == ExtensionRangeOptions.getDefaultInstance()) {
                    this.options_ = extensionRangeOptions;
                } else {
                    this.options_ = ((ExtensionRangeOptions.Builder) ExtensionRangeOptions.newBuilder(this.options_).mergeFrom(extensionRangeOptions)).buildPartial();
                }
                this.bitField0_ |= 4;
            }

            public final void p(int i) {
                this.bitField0_ |= 2;
                this.end_ = i;
            }

            public final void q(ExtensionRangeOptions extensionRangeOptions) {
                extensionRangeOptions.getClass();
                this.options_ = extensionRangeOptions;
                this.bitField0_ |= 4;
            }

            public final void r(int i) {
                this.bitField0_ |= 1;
                this.start_ = i;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<ExtensionRange, Builder> implements ExtensionRangeOrBuilder {
                private Builder() {
                    super(ExtensionRange.DEFAULT_INSTANCE);
                }

                public Builder clearEnd() {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.l();
                    return this;
                }

                public Builder clearOptions() {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.m();
                    return this;
                }

                public Builder clearStart() {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.n();
                    return this;
                }

                public int getEnd() {
                    return ((ExtensionRange) this.instance).getEnd();
                }

                public ExtensionRangeOptions getOptions() {
                    return ((ExtensionRange) this.instance).getOptions();
                }

                public int getStart() {
                    return ((ExtensionRange) this.instance).getStart();
                }

                public boolean hasEnd() {
                    return ((ExtensionRange) this.instance).hasEnd();
                }

                public boolean hasOptions() {
                    return ((ExtensionRange) this.instance).hasOptions();
                }

                public boolean hasStart() {
                    return ((ExtensionRange) this.instance).hasStart();
                }

                public Builder mergeOptions(ExtensionRangeOptions extensionRangeOptions) {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.o(extensionRangeOptions);
                    return this;
                }

                public Builder setEnd(int i) {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i2 = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.p(i);
                    return this;
                }

                /* JADX WARN: Multi-variable type inference failed */
                public Builder setOptions(ExtensionRangeOptions.Builder builder) {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) builder.build();
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.q(extensionRangeOptions);
                    return this;
                }

                public Builder setStart(int i) {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i2 = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.r(i);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }

                public Builder setOptions(ExtensionRangeOptions extensionRangeOptions) {
                    copyOnWrite();
                    ExtensionRange extensionRange = (ExtensionRange) this.instance;
                    int i = ExtensionRange.START_FIELD_NUMBER;
                    extensionRange.q(extensionRangeOptions);
                    return this;
                }
            }

            public static Builder newBuilder(ExtensionRange extensionRange) {
                return DEFAULT_INSTANCE.createBuilder(extensionRange);
            }

            public static ExtensionRange parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static ExtensionRange parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static ExtensionRange parseFrom(ByteString byteString) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static ExtensionRange parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static ExtensionRange parseFrom(byte[] bArr) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static ExtensionRange parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static ExtensionRange parseFrom(InputStream inputStream) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static ExtensionRange parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static ExtensionRange parseFrom(CodedInputStream codedInputStream) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static ExtensionRange parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ExtensionRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class ReservedRange extends GeneratedMessageLite<ReservedRange, Builder> implements ReservedRangeOrBuilder {
            private static final ReservedRange DEFAULT_INSTANCE;
            public static final int END_FIELD_NUMBER = 2;
            private static volatile Parser<ReservedRange> PARSER = null;
            public static final int START_FIELD_NUMBER = 1;
            private int bitField0_;
            private int end_;
            private int start_;

            static {
                ReservedRange reservedRange = new ReservedRange();
                DEFAULT_INSTANCE = reservedRange;
                GeneratedMessageLite.registerDefaultInstance(ReservedRange.class, reservedRange);
            }

            private ReservedRange() {
            }

            public static ReservedRange getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static ReservedRange parseDelimitedFrom(InputStream inputStream) {
                return (ReservedRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static ReservedRange parseFrom(ByteBuffer byteBuffer) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<ReservedRange> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new ReservedRange();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001င\u0000\u0002င\u0001", new Object[]{"bitField0_", "start_", "end_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<ReservedRange> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (ReservedRange.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public int getEnd() {
                return this.end_;
            }

            public int getStart() {
                return this.start_;
            }

            public boolean hasEnd() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasStart() {
                return (this.bitField0_ & 1) != 0;
            }

            public final void l() {
                this.bitField0_ &= -3;
                this.end_ = 0;
            }

            public final void m() {
                this.bitField0_ &= -2;
                this.start_ = 0;
            }

            public final void n(int i) {
                this.bitField0_ |= 2;
                this.end_ = i;
            }

            public final void o(int i) {
                this.bitField0_ |= 1;
                this.start_ = i;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<ReservedRange, Builder> implements ReservedRangeOrBuilder {
                private Builder() {
                    super(ReservedRange.DEFAULT_INSTANCE);
                }

                public Builder clearEnd() {
                    copyOnWrite();
                    ReservedRange reservedRange = (ReservedRange) this.instance;
                    int i = ReservedRange.START_FIELD_NUMBER;
                    reservedRange.l();
                    return this;
                }

                public Builder clearStart() {
                    copyOnWrite();
                    ReservedRange reservedRange = (ReservedRange) this.instance;
                    int i = ReservedRange.START_FIELD_NUMBER;
                    reservedRange.m();
                    return this;
                }

                public int getEnd() {
                    return ((ReservedRange) this.instance).getEnd();
                }

                public int getStart() {
                    return ((ReservedRange) this.instance).getStart();
                }

                public boolean hasEnd() {
                    return ((ReservedRange) this.instance).hasEnd();
                }

                public boolean hasStart() {
                    return ((ReservedRange) this.instance).hasStart();
                }

                public Builder setEnd(int i) {
                    copyOnWrite();
                    ReservedRange reservedRange = (ReservedRange) this.instance;
                    int i2 = ReservedRange.START_FIELD_NUMBER;
                    reservedRange.n(i);
                    return this;
                }

                public Builder setStart(int i) {
                    copyOnWrite();
                    ReservedRange reservedRange = (ReservedRange) this.instance;
                    int i2 = ReservedRange.START_FIELD_NUMBER;
                    reservedRange.o(i);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(ReservedRange reservedRange) {
                return DEFAULT_INSTANCE.createBuilder(reservedRange);
            }

            public static ReservedRange parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static ReservedRange parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static ReservedRange parseFrom(ByteString byteString) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static ReservedRange parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static ReservedRange parseFrom(byte[] bArr) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static ReservedRange parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static ReservedRange parseFrom(InputStream inputStream) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static ReservedRange parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static ReservedRange parseFrom(CodedInputStream codedInputStream) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static ReservedRange parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (ReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<DescriptorProto, Builder> implements DescriptorProtoOrBuilder {
            private Builder() {
                super(DescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder addAllEnumType(Iterable<? extends EnumDescriptorProto> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.l(iterable);
                return this;
            }

            public Builder addAllExtension(Iterable<? extends FieldDescriptorProto> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.m(iterable);
                return this;
            }

            public Builder addAllExtensionRange(Iterable<? extends ExtensionRange> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.n(iterable);
                return this;
            }

            public Builder addAllField(Iterable<? extends FieldDescriptorProto> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.o(iterable);
                return this;
            }

            public Builder addAllNestedType(Iterable<? extends DescriptorProto> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.p(iterable);
                return this;
            }

            public Builder addAllOneofDecl(Iterable<? extends OneofDescriptorProto> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.q(iterable);
                return this;
            }

            public Builder addAllReservedName(Iterable<String> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.r(iterable);
                return this;
            }

            public Builder addAllReservedRange(Iterable<? extends ReservedRange> iterable) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.s(iterable);
                return this;
            }

            public Builder addEnumType(EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.u(enumDescriptorProtoBuild);
                return this;
            }

            public Builder addExtension(FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.w(fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addExtensionRange(ExtensionRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ExtensionRange extensionRangeBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.y(extensionRangeBuild);
                return this;
            }

            public Builder addField(FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.A(fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addNestedType(Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.C(descriptorProtoBuild);
                return this;
            }

            public Builder addOneofDecl(OneofDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                OneofDescriptorProto oneofDescriptorProtoBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.E(oneofDescriptorProtoBuild);
                return this;
            }

            public Builder addReservedName(String str) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.F(str);
                return this;
            }

            public Builder addReservedNameBytes(ByteString byteString) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.G(byteString);
                return this;
            }

            public Builder addReservedRange(ReservedRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ReservedRange reservedRangeBuild = builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.I(reservedRangeBuild);
                return this;
            }

            public Builder clearEnumType() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.J();
                return this;
            }

            public Builder clearExtension() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.K();
                return this;
            }

            public Builder clearExtensionRange() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.L();
                return this;
            }

            public Builder clearField() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.M();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.N();
                return this;
            }

            public Builder clearNestedType() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.O();
                return this;
            }

            public Builder clearOneofDecl() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.P();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.Q();
                return this;
            }

            public Builder clearReservedName() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.R();
                return this;
            }

            public Builder clearReservedRange() {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.S();
                return this;
            }

            public EnumDescriptorProto getEnumType(int i) {
                return ((DescriptorProto) this.instance).getEnumType(i);
            }

            public int getEnumTypeCount() {
                return ((DescriptorProto) this.instance).getEnumTypeCount();
            }

            public List<EnumDescriptorProto> getEnumTypeList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getEnumTypeList());
            }

            public FieldDescriptorProto getExtension(int i) {
                return ((DescriptorProto) this.instance).getExtension(i);
            }

            public int getExtensionCount() {
                return ((DescriptorProto) this.instance).getExtensionCount();
            }

            public List<FieldDescriptorProto> getExtensionList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getExtensionList());
            }

            public ExtensionRange getExtensionRange(int i) {
                return ((DescriptorProto) this.instance).getExtensionRange(i);
            }

            public int getExtensionRangeCount() {
                return ((DescriptorProto) this.instance).getExtensionRangeCount();
            }

            public List<ExtensionRange> getExtensionRangeList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getExtensionRangeList());
            }

            public FieldDescriptorProto getField(int i) {
                return ((DescriptorProto) this.instance).getField(i);
            }

            public int getFieldCount() {
                return ((DescriptorProto) this.instance).getFieldCount();
            }

            public List<FieldDescriptorProto> getFieldList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getFieldList());
            }

            public String getName() {
                return ((DescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((DescriptorProto) this.instance).getNameBytes();
            }

            public DescriptorProto getNestedType(int i) {
                return ((DescriptorProto) this.instance).getNestedType(i);
            }

            public int getNestedTypeCount() {
                return ((DescriptorProto) this.instance).getNestedTypeCount();
            }

            public List<DescriptorProto> getNestedTypeList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getNestedTypeList());
            }

            public OneofDescriptorProto getOneofDecl(int i) {
                return ((DescriptorProto) this.instance).getOneofDecl(i);
            }

            public int getOneofDeclCount() {
                return ((DescriptorProto) this.instance).getOneofDeclCount();
            }

            public List<OneofDescriptorProto> getOneofDeclList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getOneofDeclList());
            }

            public MessageOptions getOptions() {
                return ((DescriptorProto) this.instance).getOptions();
            }

            public String getReservedName(int i) {
                return ((DescriptorProto) this.instance).getReservedName(i);
            }

            public ByteString getReservedNameBytes(int i) {
                return ((DescriptorProto) this.instance).getReservedNameBytes(i);
            }

            public int getReservedNameCount() {
                return ((DescriptorProto) this.instance).getReservedNameCount();
            }

            public List<String> getReservedNameList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getReservedNameList());
            }

            public ReservedRange getReservedRange(int i) {
                return ((DescriptorProto) this.instance).getReservedRange(i);
            }

            public int getReservedRangeCount() {
                return ((DescriptorProto) this.instance).getReservedRangeCount();
            }

            public List<ReservedRange> getReservedRangeList() {
                return Collections.unmodifiableList(((DescriptorProto) this.instance).getReservedRangeList());
            }

            public boolean hasName() {
                return ((DescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((DescriptorProto) this.instance).hasOptions();
            }

            public Builder mergeOptions(MessageOptions messageOptions) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.b0(messageOptions);
                return this;
            }

            public Builder removeEnumType(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.c0(i);
                return this;
            }

            public Builder removeExtension(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.d0(i);
                return this;
            }

            public Builder removeExtensionRange(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.e0(i);
                return this;
            }

            public Builder removeField(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.f0(i);
                return this;
            }

            public Builder removeNestedType(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.g0(i);
                return this;
            }

            public Builder removeOneofDecl(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.h0(i);
                return this;
            }

            public Builder removeReservedRange(int i) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.i0(i);
                return this;
            }

            public Builder setEnumType(int i, EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.j0(i, enumDescriptorProtoBuild);
                return this;
            }

            public Builder setExtension(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.k0(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder setExtensionRange(int i, ExtensionRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ExtensionRange extensionRangeBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.l0(i, extensionRangeBuild);
                return this;
            }

            public Builder setField(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.m0(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.n0(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.o0(byteString);
                return this;
            }

            public Builder setNestedType(int i, Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.p0(i, descriptorProtoBuild);
                return this;
            }

            public Builder setOneofDecl(int i, OneofDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                OneofDescriptorProto oneofDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.q0(i, oneofDescriptorProtoBuild);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(MessageOptions.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                MessageOptions messageOptions = (MessageOptions) builder.build();
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.r0(messageOptions);
                return this;
            }

            public Builder setReservedName(int i, String str) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.s0(i, str);
                return this;
            }

            public Builder setReservedRange(int i, ReservedRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ReservedRange reservedRangeBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.t0(i, reservedRangeBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addEnumType(int i, EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.t(i, enumDescriptorProto);
                return this;
            }

            public Builder addExtension(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.v(i, fieldDescriptorProto);
                return this;
            }

            public Builder addExtensionRange(int i, ExtensionRange extensionRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.x(i, extensionRange);
                return this;
            }

            public Builder addField(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.z(i, fieldDescriptorProto);
                return this;
            }

            public Builder addNestedType(int i, DescriptorProto descriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto2 = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto2.B(i, descriptorProto);
                return this;
            }

            public Builder addOneofDecl(int i, OneofDescriptorProto oneofDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.D(i, oneofDescriptorProto);
                return this;
            }

            public Builder addReservedRange(int i, ReservedRange reservedRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.H(i, reservedRange);
                return this;
            }

            public Builder setEnumType(int i, EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.j0(i, enumDescriptorProto);
                return this;
            }

            public Builder setExtension(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.k0(i, fieldDescriptorProto);
                return this;
            }

            public Builder setExtensionRange(int i, ExtensionRange extensionRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.l0(i, extensionRange);
                return this;
            }

            public Builder setField(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.m0(i, fieldDescriptorProto);
                return this;
            }

            public Builder setNestedType(int i, DescriptorProto descriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto2 = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto2.p0(i, descriptorProto);
                return this;
            }

            public Builder setOneofDecl(int i, OneofDescriptorProto oneofDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.q0(i, oneofDescriptorProto);
                return this;
            }

            public Builder setOptions(MessageOptions messageOptions) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.r0(messageOptions);
                return this;
            }

            public Builder setReservedRange(int i, ReservedRange reservedRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.t0(i, reservedRange);
                return this;
            }

            public Builder addEnumType(EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.u(enumDescriptorProto);
                return this;
            }

            public Builder addExtension(FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.w(fieldDescriptorProto);
                return this;
            }

            public Builder addExtensionRange(ExtensionRange extensionRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.y(extensionRange);
                return this;
            }

            public Builder addField(FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.A(fieldDescriptorProto);
                return this;
            }

            public Builder addNestedType(DescriptorProto descriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto2 = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto2.C(descriptorProto);
                return this;
            }

            public Builder addOneofDecl(OneofDescriptorProto oneofDescriptorProto) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.E(oneofDescriptorProto);
                return this;
            }

            public Builder addReservedRange(ReservedRange reservedRange) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                int i = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.I(reservedRange);
                return this;
            }

            public Builder addEnumType(int i, EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.t(i, enumDescriptorProtoBuild);
                return this;
            }

            public Builder addExtension(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.v(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addExtensionRange(int i, ExtensionRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ExtensionRange extensionRangeBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.x(i, extensionRangeBuild);
                return this;
            }

            public Builder addField(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.z(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addNestedType(int i, Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.B(i, descriptorProtoBuild);
                return this;
            }

            public Builder addOneofDecl(int i, OneofDescriptorProto.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                OneofDescriptorProto oneofDescriptorProtoBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.D(i, oneofDescriptorProtoBuild);
                return this;
            }

            public Builder addReservedRange(int i, ReservedRange.Builder builder) {
                copyOnWrite();
                DescriptorProto descriptorProto = (DescriptorProto) this.instance;
                ReservedRange reservedRangeBuild = builder.build();
                int i2 = DescriptorProto.NAME_FIELD_NUMBER;
                descriptorProto.H(i, reservedRangeBuild);
                return this;
            }
        }

        public static Builder newBuilder(DescriptorProto descriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(descriptorProto);
        }

        public static DescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static DescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static DescriptorProto parseFrom(ByteString byteString) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static DescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static DescriptorProto parseFrom(byte[] bArr) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static DescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static DescriptorProto parseFrom(InputStream inputStream) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static DescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static DescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static DescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (DescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class EnumDescriptorProto extends GeneratedMessageLite<EnumDescriptorProto, Builder> implements EnumDescriptorProtoOrBuilder {
        private static final EnumDescriptorProto DEFAULT_INSTANCE;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int OPTIONS_FIELD_NUMBER = 3;
        private static volatile Parser<EnumDescriptorProto> PARSER = null;
        public static final int RESERVED_NAME_FIELD_NUMBER = 5;
        public static final int RESERVED_RANGE_FIELD_NUMBER = 4;
        public static final int VALUE_FIELD_NUMBER = 2;
        private int bitField0_;
        private EnumOptions options_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private Internal.ProtobufList<EnumValueDescriptorProto> value_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<EnumReservedRange> reservedRange_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<String> reservedName_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface EnumReservedRangeOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            EnumDescriptorProto enumDescriptorProto = new EnumDescriptorProto();
            DEFAULT_INSTANCE = enumDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(EnumDescriptorProto.class, enumDescriptorProto);
        }

        private EnumDescriptorProto() {
        }

        public static EnumDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static EnumDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<EnumDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A() {
            Internal.ProtobufList<EnumReservedRange> protobufList = this.reservedRange_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.reservedRange_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void B() {
            Internal.ProtobufList<EnumValueDescriptorProto> protobufList = this.value_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.value_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void C(EnumOptions enumOptions) {
            enumOptions.getClass();
            EnumOptions enumOptions2 = this.options_;
            if (enumOptions2 == null || enumOptions2 == EnumOptions.getDefaultInstance()) {
                this.options_ = enumOptions;
            } else {
                this.options_ = ((EnumOptions.Builder) EnumOptions.newBuilder(this.options_).mergeFrom(enumOptions)).buildPartial();
            }
            this.bitField0_ |= 2;
        }

        public final void D(int i) {
            A();
            this.reservedRange_.remove(i);
        }

        public final void E(int i) {
            B();
            this.value_.remove(i);
        }

        public final void F(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void G(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void H(EnumOptions enumOptions) {
            enumOptions.getClass();
            this.options_ = enumOptions;
            this.bitField0_ |= 2;
        }

        public final void I(int i, String str) {
            str.getClass();
            z();
            this.reservedName_.set(i, str);
        }

        public final void J(int i, EnumReservedRange enumReservedRange) {
            enumReservedRange.getClass();
            A();
            this.reservedRange_.set(i, enumReservedRange);
        }

        public final void K(int i, EnumValueDescriptorProto enumValueDescriptorProto) {
            enumValueDescriptorProto.getClass();
            B();
            this.value_.set(i, enumValueDescriptorProto);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new EnumDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0001\u0005\u0005\u0000\u0003\u0002\u0001ဈ\u0000\u0002Л\u0003ᐉ\u0001\u0004\u001b\u0005\u001a", new Object[]{"bitField0_", "name_", "value_", EnumValueDescriptorProto.class, "options_", "reservedRange_", EnumReservedRange.class, "reservedName_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<EnumDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (EnumDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public EnumOptions getOptions() {
            EnumOptions enumOptions = this.options_;
            return enumOptions == null ? EnumOptions.getDefaultInstance() : enumOptions;
        }

        public String getReservedName(int i) {
            return this.reservedName_.get(i);
        }

        public ByteString getReservedNameBytes(int i) {
            return ByteString.copyFromUtf8(this.reservedName_.get(i));
        }

        public int getReservedNameCount() {
            return this.reservedName_.size();
        }

        public List<String> getReservedNameList() {
            return this.reservedName_;
        }

        public EnumReservedRange getReservedRange(int i) {
            return this.reservedRange_.get(i);
        }

        public int getReservedRangeCount() {
            return this.reservedRange_.size();
        }

        public List<EnumReservedRange> getReservedRangeList() {
            return this.reservedRange_;
        }

        public EnumReservedRangeOrBuilder getReservedRangeOrBuilder(int i) {
            return this.reservedRange_.get(i);
        }

        public List<? extends EnumReservedRangeOrBuilder> getReservedRangeOrBuilderList() {
            return this.reservedRange_;
        }

        public EnumValueDescriptorProto getValue(int i) {
            return this.value_.get(i);
        }

        public int getValueCount() {
            return this.value_.size();
        }

        public List<EnumValueDescriptorProto> getValueList() {
            return this.value_;
        }

        public EnumValueDescriptorProtoOrBuilder getValueOrBuilder(int i) {
            return this.value_.get(i);
        }

        public List<? extends EnumValueDescriptorProtoOrBuilder> getValueOrBuilderList() {
            return this.value_;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void l(Iterable iterable) {
            z();
            AbstractMessageLite.addAll(iterable, this.reservedName_);
        }

        public final void m(Iterable iterable) {
            A();
            AbstractMessageLite.addAll(iterable, this.reservedRange_);
        }

        public final void n(Iterable iterable) {
            B();
            AbstractMessageLite.addAll(iterable, this.value_);
        }

        public final void o(String str) {
            str.getClass();
            z();
            this.reservedName_.add(str);
        }

        public final void p(ByteString byteString) {
            z();
            this.reservedName_.add(byteString.toStringUtf8());
        }

        public final void q(int i, EnumReservedRange enumReservedRange) {
            enumReservedRange.getClass();
            A();
            this.reservedRange_.add(i, enumReservedRange);
        }

        public final void r(EnumReservedRange enumReservedRange) {
            enumReservedRange.getClass();
            A();
            this.reservedRange_.add(enumReservedRange);
        }

        public final void s(int i, EnumValueDescriptorProto enumValueDescriptorProto) {
            enumValueDescriptorProto.getClass();
            B();
            this.value_.add(i, enumValueDescriptorProto);
        }

        public final void t(EnumValueDescriptorProto enumValueDescriptorProto) {
            enumValueDescriptorProto.getClass();
            B();
            this.value_.add(enumValueDescriptorProto);
        }

        public final void u() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void v() {
            this.options_ = null;
            this.bitField0_ &= -3;
        }

        public final void w() {
            this.reservedName_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void x() {
            this.reservedRange_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void y() {
            this.value_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void z() {
            Internal.ProtobufList<String> protobufList = this.reservedName_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.reservedName_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class EnumReservedRange extends GeneratedMessageLite<EnumReservedRange, Builder> implements EnumReservedRangeOrBuilder {
            private static final EnumReservedRange DEFAULT_INSTANCE;
            public static final int END_FIELD_NUMBER = 2;
            private static volatile Parser<EnumReservedRange> PARSER = null;
            public static final int START_FIELD_NUMBER = 1;
            private int bitField0_;
            private int end_;
            private int start_;

            static {
                EnumReservedRange enumReservedRange = new EnumReservedRange();
                DEFAULT_INSTANCE = enumReservedRange;
                GeneratedMessageLite.registerDefaultInstance(EnumReservedRange.class, enumReservedRange);
            }

            private EnumReservedRange() {
            }

            public static EnumReservedRange getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static EnumReservedRange parseDelimitedFrom(InputStream inputStream) {
                return (EnumReservedRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static EnumReservedRange parseFrom(ByteBuffer byteBuffer) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<EnumReservedRange> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new EnumReservedRange();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001င\u0000\u0002င\u0001", new Object[]{"bitField0_", "start_", "end_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<EnumReservedRange> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (EnumReservedRange.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public int getEnd() {
                return this.end_;
            }

            public int getStart() {
                return this.start_;
            }

            public boolean hasEnd() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasStart() {
                return (this.bitField0_ & 1) != 0;
            }

            public final void l() {
                this.bitField0_ &= -3;
                this.end_ = 0;
            }

            public final void m() {
                this.bitField0_ &= -2;
                this.start_ = 0;
            }

            public final void n(int i) {
                this.bitField0_ |= 2;
                this.end_ = i;
            }

            public final void o(int i) {
                this.bitField0_ |= 1;
                this.start_ = i;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<EnumReservedRange, Builder> implements EnumReservedRangeOrBuilder {
                private Builder() {
                    super(EnumReservedRange.DEFAULT_INSTANCE);
                }

                public Builder clearEnd() {
                    copyOnWrite();
                    EnumReservedRange enumReservedRange = (EnumReservedRange) this.instance;
                    int i = EnumReservedRange.START_FIELD_NUMBER;
                    enumReservedRange.l();
                    return this;
                }

                public Builder clearStart() {
                    copyOnWrite();
                    EnumReservedRange enumReservedRange = (EnumReservedRange) this.instance;
                    int i = EnumReservedRange.START_FIELD_NUMBER;
                    enumReservedRange.m();
                    return this;
                }

                public int getEnd() {
                    return ((EnumReservedRange) this.instance).getEnd();
                }

                public int getStart() {
                    return ((EnumReservedRange) this.instance).getStart();
                }

                public boolean hasEnd() {
                    return ((EnumReservedRange) this.instance).hasEnd();
                }

                public boolean hasStart() {
                    return ((EnumReservedRange) this.instance).hasStart();
                }

                public Builder setEnd(int i) {
                    copyOnWrite();
                    EnumReservedRange enumReservedRange = (EnumReservedRange) this.instance;
                    int i2 = EnumReservedRange.START_FIELD_NUMBER;
                    enumReservedRange.n(i);
                    return this;
                }

                public Builder setStart(int i) {
                    copyOnWrite();
                    EnumReservedRange enumReservedRange = (EnumReservedRange) this.instance;
                    int i2 = EnumReservedRange.START_FIELD_NUMBER;
                    enumReservedRange.o(i);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(EnumReservedRange enumReservedRange) {
                return DEFAULT_INSTANCE.createBuilder(enumReservedRange);
            }

            public static EnumReservedRange parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static EnumReservedRange parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static EnumReservedRange parseFrom(ByteString byteString) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static EnumReservedRange parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static EnumReservedRange parseFrom(byte[] bArr) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static EnumReservedRange parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static EnumReservedRange parseFrom(InputStream inputStream) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static EnumReservedRange parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static EnumReservedRange parseFrom(CodedInputStream codedInputStream) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static EnumReservedRange parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EnumReservedRange) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<EnumDescriptorProto, Builder> implements EnumDescriptorProtoOrBuilder {
            private Builder() {
                super(EnumDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder addAllReservedName(Iterable<String> iterable) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.l(iterable);
                return this;
            }

            public Builder addAllReservedRange(Iterable<? extends EnumReservedRange> iterable) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.m(iterable);
                return this;
            }

            public Builder addAllValue(Iterable<? extends EnumValueDescriptorProto> iterable) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.n(iterable);
                return this;
            }

            public Builder addReservedName(String str) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.o(str);
                return this;
            }

            public Builder addReservedNameBytes(ByteString byteString) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.p(byteString);
                return this;
            }

            public Builder addReservedRange(EnumReservedRange.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumReservedRange enumReservedRangeBuild = builder.build();
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.r(enumReservedRangeBuild);
                return this;
            }

            public Builder addValue(EnumValueDescriptorProto.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumValueDescriptorProto enumValueDescriptorProtoBuild = builder.build();
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.t(enumValueDescriptorProtoBuild);
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.u();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.v();
                return this;
            }

            public Builder clearReservedName() {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.w();
                return this;
            }

            public Builder clearReservedRange() {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.x();
                return this;
            }

            public Builder clearValue() {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.y();
                return this;
            }

            public String getName() {
                return ((EnumDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((EnumDescriptorProto) this.instance).getNameBytes();
            }

            public EnumOptions getOptions() {
                return ((EnumDescriptorProto) this.instance).getOptions();
            }

            public String getReservedName(int i) {
                return ((EnumDescriptorProto) this.instance).getReservedName(i);
            }

            public ByteString getReservedNameBytes(int i) {
                return ((EnumDescriptorProto) this.instance).getReservedNameBytes(i);
            }

            public int getReservedNameCount() {
                return ((EnumDescriptorProto) this.instance).getReservedNameCount();
            }

            public List<String> getReservedNameList() {
                return Collections.unmodifiableList(((EnumDescriptorProto) this.instance).getReservedNameList());
            }

            public EnumReservedRange getReservedRange(int i) {
                return ((EnumDescriptorProto) this.instance).getReservedRange(i);
            }

            public int getReservedRangeCount() {
                return ((EnumDescriptorProto) this.instance).getReservedRangeCount();
            }

            public List<EnumReservedRange> getReservedRangeList() {
                return Collections.unmodifiableList(((EnumDescriptorProto) this.instance).getReservedRangeList());
            }

            public EnumValueDescriptorProto getValue(int i) {
                return ((EnumDescriptorProto) this.instance).getValue(i);
            }

            public int getValueCount() {
                return ((EnumDescriptorProto) this.instance).getValueCount();
            }

            public List<EnumValueDescriptorProto> getValueList() {
                return Collections.unmodifiableList(((EnumDescriptorProto) this.instance).getValueList());
            }

            public boolean hasName() {
                return ((EnumDescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((EnumDescriptorProto) this.instance).hasOptions();
            }

            public Builder mergeOptions(EnumOptions enumOptions) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.C(enumOptions);
                return this;
            }

            public Builder removeReservedRange(int i) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.D(i);
                return this;
            }

            public Builder removeValue(int i) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.E(i);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.F(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.G(byteString);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(EnumOptions.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumOptions enumOptions = (EnumOptions) builder.build();
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.H(enumOptions);
                return this;
            }

            public Builder setReservedName(int i, String str) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.I(i, str);
                return this;
            }

            public Builder setReservedRange(int i, EnumReservedRange.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumReservedRange enumReservedRangeBuild = builder.build();
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.J(i, enumReservedRangeBuild);
                return this;
            }

            public Builder setValue(int i, EnumValueDescriptorProto.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumValueDescriptorProto enumValueDescriptorProtoBuild = builder.build();
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.K(i, enumValueDescriptorProtoBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addReservedRange(int i, EnumReservedRange enumReservedRange) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.q(i, enumReservedRange);
                return this;
            }

            public Builder addValue(int i, EnumValueDescriptorProto enumValueDescriptorProto) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.s(i, enumValueDescriptorProto);
                return this;
            }

            public Builder setOptions(EnumOptions enumOptions) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.H(enumOptions);
                return this;
            }

            public Builder setReservedRange(int i, EnumReservedRange enumReservedRange) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.J(i, enumReservedRange);
                return this;
            }

            public Builder setValue(int i, EnumValueDescriptorProto enumValueDescriptorProto) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.K(i, enumValueDescriptorProto);
                return this;
            }

            public Builder addReservedRange(EnumReservedRange enumReservedRange) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.r(enumReservedRange);
                return this;
            }

            public Builder addValue(EnumValueDescriptorProto enumValueDescriptorProto) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                int i = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.t(enumValueDescriptorProto);
                return this;
            }

            public Builder addReservedRange(int i, EnumReservedRange.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumReservedRange enumReservedRangeBuild = builder.build();
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.q(i, enumReservedRangeBuild);
                return this;
            }

            public Builder addValue(int i, EnumValueDescriptorProto.Builder builder) {
                copyOnWrite();
                EnumDescriptorProto enumDescriptorProto = (EnumDescriptorProto) this.instance;
                EnumValueDescriptorProto enumValueDescriptorProtoBuild = builder.build();
                int i2 = EnumDescriptorProto.NAME_FIELD_NUMBER;
                enumDescriptorProto.s(i, enumValueDescriptorProtoBuild);
                return this;
            }
        }

        public static Builder newBuilder(EnumDescriptorProto enumDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(enumDescriptorProto);
        }

        public static EnumDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static EnumDescriptorProto parseFrom(ByteString byteString) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static EnumDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static EnumDescriptorProto parseFrom(byte[] bArr) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static EnumDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static EnumDescriptorProto parseFrom(InputStream inputStream) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static EnumDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ExtensionRangeOptions extends GeneratedMessageLite.ExtendableMessage<ExtensionRangeOptions, Builder> implements ExtensionRangeOptionsOrBuilder {
        public static final int DECLARATION_FIELD_NUMBER = 2;
        private static final ExtensionRangeOptions DEFAULT_INSTANCE;
        public static final int FEATURES_FIELD_NUMBER = 50;
        private static volatile Parser<ExtensionRangeOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        public static final int VERIFICATION_FIELD_NUMBER = 3;
        private int bitField0_;
        private FeatureSet features_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<Declaration> declaration_ = GeneratedMessageLite.emptyProtobufList();
        private int verification_ = 1;

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface DeclarationOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            ExtensionRangeOptions extensionRangeOptions = new ExtensionRangeOptions();
            DEFAULT_INSTANCE = extensionRangeOptions;
            GeneratedMessageLite.registerDefaultInstance(ExtensionRangeOptions.class, extensionRangeOptions);
        }

        private ExtensionRangeOptions() {
        }

        public static ExtensionRangeOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static ExtensionRangeOptions parseDelimitedFrom(InputStream inputStream) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ExtensionRangeOptions parseFrom(ByteBuffer byteBuffer) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<ExtensionRangeOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void A(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 1;
        }

        public final void B(int i) {
            y();
            this.declaration_.remove(i);
        }

        public final void C(int i) {
            z();
            this.uninterpretedOption_.remove(i);
        }

        public final void D(int i, Declaration declaration) {
            declaration.getClass();
            y();
            this.declaration_.set(i, declaration);
        }

        public final void E(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 1;
        }

        public final void F(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            z();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        public final void G(VerificationState verificationState) {
            this.verification_ = verificationState.getNumber();
            this.bitField0_ |= 2;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new ExtensionRangeOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0004\u0000\u0001\u0002ϧ\u0004\u0000\u0002\u0002\u0002\u001b\u0003᠌\u00012ᐉ\u0000ϧЛ", new Object[]{"bitField0_", "declaration_", Declaration.class, "verification_", VerificationState.internalGetVerifier(), "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<ExtensionRangeOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (ExtensionRangeOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public Declaration getDeclaration(int i) {
            return this.declaration_.get(i);
        }

        public int getDeclarationCount() {
            return this.declaration_.size();
        }

        public List<Declaration> getDeclarationList() {
            return this.declaration_;
        }

        public DeclarationOrBuilder getDeclarationOrBuilder(int i) {
            return this.declaration_.get(i);
        }

        public List<? extends DeclarationOrBuilder> getDeclarationOrBuilderList() {
            return this.declaration_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public VerificationState getVerification() {
            VerificationState verificationStateForNumber = VerificationState.forNumber(this.verification_);
            return verificationStateForNumber == null ? VerificationState.UNVERIFIED : verificationStateForNumber;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasVerification() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void o(Iterable iterable) {
            y();
            AbstractMessageLite.addAll(iterable, this.declaration_);
        }

        public final void p(Iterable iterable) {
            z();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void q(int i, Declaration declaration) {
            declaration.getClass();
            y();
            this.declaration_.add(i, declaration);
        }

        public final void r(Declaration declaration) {
            declaration.getClass();
            y();
            this.declaration_.add(declaration);
        }

        public final void s(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            z();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void t(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            z();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void u() {
            this.declaration_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void v() {
            this.features_ = null;
            this.bitField0_ &= -2;
        }

        public final void w() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void x() {
            this.bitField0_ &= -3;
            this.verification_ = 1;
        }

        public final void y() {
            Internal.ProtobufList<Declaration> protobufList = this.declaration_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.declaration_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void z() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Declaration extends GeneratedMessageLite<Declaration, Builder> implements DeclarationOrBuilder {
            private static final Declaration DEFAULT_INSTANCE;
            public static final int FULL_NAME_FIELD_NUMBER = 2;
            public static final int NUMBER_FIELD_NUMBER = 1;
            private static volatile Parser<Declaration> PARSER = null;
            public static final int REPEATED_FIELD_NUMBER = 6;
            public static final int RESERVED_FIELD_NUMBER = 5;
            public static final int TYPE_FIELD_NUMBER = 3;
            private int bitField0_;
            private int number_;
            private boolean repeated_;
            private boolean reserved_;
            private String fullName_ = "";
            private String type_ = "";

            static {
                Declaration declaration = new Declaration();
                DEFAULT_INSTANCE = declaration;
                GeneratedMessageLite.registerDefaultInstance(Declaration.class, declaration);
            }

            private Declaration() {
            }

            public static Declaration getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static Declaration parseDelimitedFrom(InputStream inputStream) {
                return (Declaration) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Declaration parseFrom(ByteBuffer byteBuffer) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<Declaration> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new Declaration();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0001\u0006\u0005\u0000\u0000\u0000\u0001င\u0000\u0002ဈ\u0001\u0003ဈ\u0002\u0005ဇ\u0003\u0006ဇ\u0004", new Object[]{"bitField0_", "number_", "fullName_", "type_", "reserved_", "repeated_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<Declaration> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (Declaration.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public String getFullName() {
                return this.fullName_;
            }

            public ByteString getFullNameBytes() {
                return ByteString.copyFromUtf8(this.fullName_);
            }

            public int getNumber() {
                return this.number_;
            }

            public boolean getRepeated() {
                return this.repeated_;
            }

            public boolean getReserved() {
                return this.reserved_;
            }

            public String getType() {
                return this.type_;
            }

            public ByteString getTypeBytes() {
                return ByteString.copyFromUtf8(this.type_);
            }

            public boolean hasFullName() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasNumber() {
                return (this.bitField0_ & 1) != 0;
            }

            public boolean hasRepeated() {
                return (this.bitField0_ & 16) != 0;
            }

            public boolean hasReserved() {
                return (this.bitField0_ & 8) != 0;
            }

            public boolean hasType() {
                return (this.bitField0_ & 4) != 0;
            }

            public final void l() {
                this.bitField0_ &= -3;
                this.fullName_ = getDefaultInstance().getFullName();
            }

            public final void m() {
                this.bitField0_ &= -2;
                this.number_ = 0;
            }

            public final void n() {
                this.bitField0_ &= -17;
                this.repeated_ = false;
            }

            public final void o() {
                this.bitField0_ &= -9;
                this.reserved_ = false;
            }

            public final void p() {
                this.bitField0_ &= -5;
                this.type_ = getDefaultInstance().getType();
            }

            public final void q(String str) {
                str.getClass();
                this.bitField0_ |= 2;
                this.fullName_ = str;
            }

            public final void r(ByteString byteString) {
                this.fullName_ = byteString.toStringUtf8();
                this.bitField0_ |= 2;
            }

            public final void s(int i) {
                this.bitField0_ |= 1;
                this.number_ = i;
            }

            public final void t(boolean z) {
                this.bitField0_ |= 16;
                this.repeated_ = z;
            }

            public final void u(boolean z) {
                this.bitField0_ |= 8;
                this.reserved_ = z;
            }

            public final void v(String str) {
                str.getClass();
                this.bitField0_ |= 4;
                this.type_ = str;
            }

            public final void w(ByteString byteString) {
                this.type_ = byteString.toStringUtf8();
                this.bitField0_ |= 4;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<Declaration, Builder> implements DeclarationOrBuilder {
                private Builder() {
                    super(Declaration.DEFAULT_INSTANCE);
                }

                public Builder clearFullName() {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.l();
                    return this;
                }

                public Builder clearNumber() {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.m();
                    return this;
                }

                public Builder clearRepeated() {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.n();
                    return this;
                }

                public Builder clearReserved() {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.o();
                    return this;
                }

                public Builder clearType() {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.p();
                    return this;
                }

                public String getFullName() {
                    return ((Declaration) this.instance).getFullName();
                }

                public ByteString getFullNameBytes() {
                    return ((Declaration) this.instance).getFullNameBytes();
                }

                public int getNumber() {
                    return ((Declaration) this.instance).getNumber();
                }

                public boolean getRepeated() {
                    return ((Declaration) this.instance).getRepeated();
                }

                public boolean getReserved() {
                    return ((Declaration) this.instance).getReserved();
                }

                public String getType() {
                    return ((Declaration) this.instance).getType();
                }

                public ByteString getTypeBytes() {
                    return ((Declaration) this.instance).getTypeBytes();
                }

                public boolean hasFullName() {
                    return ((Declaration) this.instance).hasFullName();
                }

                public boolean hasNumber() {
                    return ((Declaration) this.instance).hasNumber();
                }

                public boolean hasRepeated() {
                    return ((Declaration) this.instance).hasRepeated();
                }

                public boolean hasReserved() {
                    return ((Declaration) this.instance).hasReserved();
                }

                public boolean hasType() {
                    return ((Declaration) this.instance).hasType();
                }

                public Builder setFullName(String str) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.q(str);
                    return this;
                }

                public Builder setFullNameBytes(ByteString byteString) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.r(byteString);
                    return this;
                }

                public Builder setNumber(int i) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i2 = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.s(i);
                    return this;
                }

                public Builder setRepeated(boolean z) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.t(z);
                    return this;
                }

                public Builder setReserved(boolean z) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.u(z);
                    return this;
                }

                public Builder setType(String str) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.v(str);
                    return this;
                }

                public Builder setTypeBytes(ByteString byteString) {
                    copyOnWrite();
                    Declaration declaration = (Declaration) this.instance;
                    int i = Declaration.NUMBER_FIELD_NUMBER;
                    declaration.w(byteString);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(Declaration declaration) {
                return DEFAULT_INSTANCE.createBuilder(declaration);
            }

            public static Declaration parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Declaration parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static Declaration parseFrom(ByteString byteString) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static Declaration parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static Declaration parseFrom(byte[] bArr) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static Declaration parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static Declaration parseFrom(InputStream inputStream) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Declaration parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Declaration parseFrom(CodedInputStream codedInputStream) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static Declaration parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Declaration) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<ExtensionRangeOptions, Builder> implements ExtensionRangeOptionsOrBuilder {
            private Builder() {
                super(ExtensionRangeOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllDeclaration(Iterable<? extends Declaration> iterable) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.o(iterable);
                return this;
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.p(iterable);
                return this;
            }

            public Builder addDeclaration(Declaration.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                Declaration declarationBuild = builder.build();
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.r(declarationBuild);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.t(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearDeclaration() {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.u();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.v();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.w();
                return this;
            }

            public Builder clearVerification() {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.x();
                return this;
            }

            public Declaration getDeclaration(int i) {
                return ((ExtensionRangeOptions) this.instance).getDeclaration(i);
            }

            public int getDeclarationCount() {
                return ((ExtensionRangeOptions) this.instance).getDeclarationCount();
            }

            public List<Declaration> getDeclarationList() {
                return Collections.unmodifiableList(((ExtensionRangeOptions) this.instance).getDeclarationList());
            }

            public FeatureSet getFeatures() {
                return ((ExtensionRangeOptions) this.instance).getFeatures();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((ExtensionRangeOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((ExtensionRangeOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((ExtensionRangeOptions) this.instance).getUninterpretedOptionList());
            }

            public VerificationState getVerification() {
                return ((ExtensionRangeOptions) this.instance).getVerification();
            }

            public boolean hasFeatures() {
                return ((ExtensionRangeOptions) this.instance).hasFeatures();
            }

            public boolean hasVerification() {
                return ((ExtensionRangeOptions) this.instance).hasVerification();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.A(featureSet);
                return this;
            }

            public Builder removeDeclaration(int i) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.B(i);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.C(i);
                return this;
            }

            public Builder setDeclaration(int i, Declaration.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                Declaration declarationBuild = builder.build();
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.D(i, declarationBuild);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.E(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.F(i, uninterpretedOptionBuild);
                return this;
            }

            public Builder setVerification(VerificationState verificationState) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.G(verificationState);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addDeclaration(int i, Declaration declaration) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.q(i, declaration);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.s(i, uninterpretedOption);
                return this;
            }

            public Builder setDeclaration(int i, Declaration declaration) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.D(i, declaration);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.E(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.F(i, uninterpretedOption);
                return this;
            }

            public Builder addDeclaration(Declaration declaration) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.r(declaration);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                int i = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.t(uninterpretedOption);
                return this;
            }

            public Builder addDeclaration(int i, Declaration.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                Declaration declarationBuild = builder.build();
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.q(i, declarationBuild);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                ExtensionRangeOptions extensionRangeOptions = (ExtensionRangeOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = ExtensionRangeOptions.UNINTERPRETED_OPTION_FIELD_NUMBER;
                extensionRangeOptions.s(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum VerificationState implements Internal.EnumLite {
            DECLARATION(0),
            UNVERIFIED(1);

            public static final int DECLARATION_VALUE = 0;
            public static final int UNVERIFIED_VALUE = 1;
            public static final c0 b = new c0();
            public final boolean a;

            /* JADX WARN: Multi-variable type inference failed */
            VerificationState(int i) {
                this.a = i;
            }

            public static VerificationState forNumber(int i) {
                if (i == 0) {
                    return DECLARATION;
                }
                if (i != 1) {
                    return null;
                }
                return UNVERIFIED;
            }

            public static Internal.EnumLiteMap<VerificationState> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return d0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a ? 1 : 0;
            }

            @Deprecated
            public static VerificationState valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(ExtensionRangeOptions extensionRangeOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(extensionRangeOptions);
        }

        public static ExtensionRangeOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ExtensionRangeOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static ExtensionRangeOptions parseFrom(ByteString byteString) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static ExtensionRangeOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static ExtensionRangeOptions parseFrom(byte[] bArr) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static ExtensionRangeOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static ExtensionRangeOptions parseFrom(InputStream inputStream) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ExtensionRangeOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ExtensionRangeOptions parseFrom(CodedInputStream codedInputStream) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static ExtensionRangeOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ExtensionRangeOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FeatureSetDefaults extends GeneratedMessageLite<FeatureSetDefaults, Builder> implements FeatureSetDefaultsOrBuilder {
        public static final int DEFAULTS_FIELD_NUMBER = 1;
        private static final FeatureSetDefaults DEFAULT_INSTANCE;
        public static final int MAXIMUM_EDITION_FIELD_NUMBER = 5;
        public static final int MINIMUM_EDITION_FIELD_NUMBER = 4;
        private static volatile Parser<FeatureSetDefaults> PARSER;
        private int bitField0_;
        private int maximumEdition_;
        private int minimumEdition_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<FeatureSetEditionDefault> defaults_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface FeatureSetEditionDefaultOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            FeatureSetDefaults featureSetDefaults = new FeatureSetDefaults();
            DEFAULT_INSTANCE = featureSetDefaults;
            GeneratedMessageLite.registerDefaultInstance(FeatureSetDefaults.class, featureSetDefaults);
        }

        private FeatureSetDefaults() {
        }

        public static FeatureSetDefaults getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static FeatureSetDefaults parseDelimitedFrom(InputStream inputStream) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FeatureSetDefaults parseFrom(ByteBuffer byteBuffer) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FeatureSetDefaults> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FeatureSetDefaults();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001\u0001\u0005\u0003\u0000\u0001\u0001\u0001Л\u0004᠌\u0000\u0005᠌\u0001", new Object[]{"bitField0_", "defaults_", FeatureSetEditionDefault.class, "minimumEdition_", Edition.internalGetVerifier(), "maximumEdition_", Edition.internalGetVerifier()});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FeatureSetDefaults> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FeatureSetDefaults.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public FeatureSetEditionDefault getDefaults(int i) {
            return this.defaults_.get(i);
        }

        public int getDefaultsCount() {
            return this.defaults_.size();
        }

        public List<FeatureSetEditionDefault> getDefaultsList() {
            return this.defaults_;
        }

        public FeatureSetEditionDefaultOrBuilder getDefaultsOrBuilder(int i) {
            return this.defaults_.get(i);
        }

        public List<? extends FeatureSetEditionDefaultOrBuilder> getDefaultsOrBuilderList() {
            return this.defaults_;
        }

        public Edition getMaximumEdition() {
            Edition editionForNumber = Edition.forNumber(this.maximumEdition_);
            return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
        }

        public Edition getMinimumEdition() {
            Edition editionForNumber = Edition.forNumber(this.minimumEdition_);
            return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
        }

        public boolean hasMaximumEdition() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasMinimumEdition() {
            return (this.bitField0_ & 1) != 0;
        }

        public final void l(Iterable iterable) {
            r();
            AbstractMessageLite.addAll(iterable, this.defaults_);
        }

        public final void m(int i, FeatureSetEditionDefault featureSetEditionDefault) {
            featureSetEditionDefault.getClass();
            r();
            this.defaults_.add(i, featureSetEditionDefault);
        }

        public final void n(FeatureSetEditionDefault featureSetEditionDefault) {
            featureSetEditionDefault.getClass();
            r();
            this.defaults_.add(featureSetEditionDefault);
        }

        public final void o() {
            this.defaults_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void p() {
            this.bitField0_ &= -3;
            this.maximumEdition_ = 0;
        }

        public final void q() {
            this.bitField0_ &= -2;
            this.minimumEdition_ = 0;
        }

        public final void r() {
            Internal.ProtobufList<FeatureSetEditionDefault> protobufList = this.defaults_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.defaults_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void s(int i) {
            r();
            this.defaults_.remove(i);
        }

        public final void t(int i, FeatureSetEditionDefault featureSetEditionDefault) {
            featureSetEditionDefault.getClass();
            r();
            this.defaults_.set(i, featureSetEditionDefault);
        }

        public final void u(Edition edition) {
            this.maximumEdition_ = edition.getNumber();
            this.bitField0_ |= 2;
        }

        public final void v(Edition edition) {
            this.minimumEdition_ = edition.getNumber();
            this.bitField0_ |= 1;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class FeatureSetEditionDefault extends GeneratedMessageLite<FeatureSetEditionDefault, Builder> implements FeatureSetEditionDefaultOrBuilder {
            private static final FeatureSetEditionDefault DEFAULT_INSTANCE;
            public static final int EDITION_FIELD_NUMBER = 3;
            public static final int FIXED_FEATURES_FIELD_NUMBER = 5;
            public static final int OVERRIDABLE_FEATURES_FIELD_NUMBER = 4;
            private static volatile Parser<FeatureSetEditionDefault> PARSER;
            private int bitField0_;
            private int edition_;
            private FeatureSet fixedFeatures_;
            private byte memoizedIsInitialized = 2;
            private FeatureSet overridableFeatures_;

            static {
                FeatureSetEditionDefault featureSetEditionDefault = new FeatureSetEditionDefault();
                DEFAULT_INSTANCE = featureSetEditionDefault;
                GeneratedMessageLite.registerDefaultInstance(FeatureSetEditionDefault.class, featureSetEditionDefault);
            }

            private FeatureSetEditionDefault() {
            }

            public static FeatureSetEditionDefault getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static FeatureSetEditionDefault parseDelimitedFrom(InputStream inputStream) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static FeatureSetEditionDefault parseFrom(ByteBuffer byteBuffer) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<FeatureSetEditionDefault> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = 0;
                switch (z.a[methodToInvoke.ordinal()]) {
                    case 1:
                        return new FeatureSetEditionDefault();
                    case 2:
                        return new Builder(i);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001\u0003\u0005\u0003\u0000\u0000\u0002\u0003᠌\u0000\u0004ᐉ\u0001\u0005ᐉ\u0002", new Object[]{"bitField0_", "edition_", Edition.internalGetVerifier(), "overridableFeatures_", "fixedFeatures_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<FeatureSetEditionDefault> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (FeatureSetEditionDefault.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return Byte.valueOf(this.memoizedIsInitialized);
                    case 7:
                        this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                        return null;
                    default:
                        kq0.g();
                        return null;
                }
            }

            public Edition getEdition() {
                Edition editionForNumber = Edition.forNumber(this.edition_);
                return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
            }

            public FeatureSet getFixedFeatures() {
                FeatureSet featureSet = this.fixedFeatures_;
                return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
            }

            public FeatureSet getOverridableFeatures() {
                FeatureSet featureSet = this.overridableFeatures_;
                return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
            }

            public boolean hasEdition() {
                return (this.bitField0_ & 1) != 0;
            }

            public boolean hasFixedFeatures() {
                return (this.bitField0_ & 4) != 0;
            }

            public boolean hasOverridableFeatures() {
                return (this.bitField0_ & 2) != 0;
            }

            public final void l() {
                this.bitField0_ &= -2;
                this.edition_ = 0;
            }

            public final void m() {
                this.fixedFeatures_ = null;
                this.bitField0_ &= -5;
            }

            public final void n() {
                this.overridableFeatures_ = null;
                this.bitField0_ &= -3;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public final void o(FeatureSet featureSet) {
                featureSet.getClass();
                FeatureSet featureSet2 = this.fixedFeatures_;
                if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                    this.fixedFeatures_ = featureSet;
                } else {
                    this.fixedFeatures_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.fixedFeatures_).mergeFrom(featureSet)).buildPartial();
                }
                this.bitField0_ |= 4;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public final void p(FeatureSet featureSet) {
                featureSet.getClass();
                FeatureSet featureSet2 = this.overridableFeatures_;
                if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                    this.overridableFeatures_ = featureSet;
                } else {
                    this.overridableFeatures_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.overridableFeatures_).mergeFrom(featureSet)).buildPartial();
                }
                this.bitField0_ |= 2;
            }

            public final void q(Edition edition) {
                this.edition_ = edition.getNumber();
                this.bitField0_ |= 1;
            }

            public final void r(FeatureSet featureSet) {
                featureSet.getClass();
                this.fixedFeatures_ = featureSet;
                this.bitField0_ |= 4;
            }

            public final void s(FeatureSet featureSet) {
                featureSet.getClass();
                this.overridableFeatures_ = featureSet;
                this.bitField0_ |= 2;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<FeatureSetEditionDefault, Builder> implements FeatureSetEditionDefaultOrBuilder {
                private Builder() {
                    super(FeatureSetEditionDefault.DEFAULT_INSTANCE);
                }

                public Builder clearEdition() {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.l();
                    return this;
                }

                public Builder clearFixedFeatures() {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.m();
                    return this;
                }

                public Builder clearOverridableFeatures() {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.n();
                    return this;
                }

                public Edition getEdition() {
                    return ((FeatureSetEditionDefault) this.instance).getEdition();
                }

                public FeatureSet getFixedFeatures() {
                    return ((FeatureSetEditionDefault) this.instance).getFixedFeatures();
                }

                public FeatureSet getOverridableFeatures() {
                    return ((FeatureSetEditionDefault) this.instance).getOverridableFeatures();
                }

                public boolean hasEdition() {
                    return ((FeatureSetEditionDefault) this.instance).hasEdition();
                }

                public boolean hasFixedFeatures() {
                    return ((FeatureSetEditionDefault) this.instance).hasFixedFeatures();
                }

                public boolean hasOverridableFeatures() {
                    return ((FeatureSetEditionDefault) this.instance).hasOverridableFeatures();
                }

                public Builder mergeFixedFeatures(FeatureSet featureSet) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.o(featureSet);
                    return this;
                }

                public Builder mergeOverridableFeatures(FeatureSet featureSet) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.p(featureSet);
                    return this;
                }

                public Builder setEdition(Edition edition) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.q(edition);
                    return this;
                }

                /* JADX WARN: Multi-variable type inference failed */
                public Builder setFixedFeatures(FeatureSet.Builder builder) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    FeatureSet featureSet = (FeatureSet) builder.build();
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.r(featureSet);
                    return this;
                }

                /* JADX WARN: Multi-variable type inference failed */
                public Builder setOverridableFeatures(FeatureSet.Builder builder) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    FeatureSet featureSet = (FeatureSet) builder.build();
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.s(featureSet);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }

                public Builder setFixedFeatures(FeatureSet featureSet) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.r(featureSet);
                    return this;
                }

                public Builder setOverridableFeatures(FeatureSet featureSet) {
                    copyOnWrite();
                    FeatureSetEditionDefault featureSetEditionDefault = (FeatureSetEditionDefault) this.instance;
                    int i = FeatureSetEditionDefault.EDITION_FIELD_NUMBER;
                    featureSetEditionDefault.s(featureSet);
                    return this;
                }
            }

            public static Builder newBuilder(FeatureSetEditionDefault featureSetEditionDefault) {
                return DEFAULT_INSTANCE.createBuilder(featureSetEditionDefault);
            }

            public static FeatureSetEditionDefault parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static FeatureSetEditionDefault parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static FeatureSetEditionDefault parseFrom(ByteString byteString) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static FeatureSetEditionDefault parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static FeatureSetEditionDefault parseFrom(byte[] bArr) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static FeatureSetEditionDefault parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static FeatureSetEditionDefault parseFrom(InputStream inputStream) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static FeatureSetEditionDefault parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static FeatureSetEditionDefault parseFrom(CodedInputStream codedInputStream) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static FeatureSetEditionDefault parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSetEditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<FeatureSetDefaults, Builder> implements FeatureSetDefaultsOrBuilder {
            private Builder() {
                super(FeatureSetDefaults.DEFAULT_INSTANCE);
            }

            public Builder addAllDefaults(Iterable<? extends FeatureSetEditionDefault> iterable) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.l(iterable);
                return this;
            }

            public Builder addDefaults(FeatureSetEditionDefault.Builder builder) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                FeatureSetEditionDefault featureSetEditionDefaultBuild = builder.build();
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.n(featureSetEditionDefaultBuild);
                return this;
            }

            public Builder clearDefaults() {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.o();
                return this;
            }

            public Builder clearMaximumEdition() {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.p();
                return this;
            }

            public Builder clearMinimumEdition() {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.q();
                return this;
            }

            public FeatureSetEditionDefault getDefaults(int i) {
                return ((FeatureSetDefaults) this.instance).getDefaults(i);
            }

            public int getDefaultsCount() {
                return ((FeatureSetDefaults) this.instance).getDefaultsCount();
            }

            public List<FeatureSetEditionDefault> getDefaultsList() {
                return Collections.unmodifiableList(((FeatureSetDefaults) this.instance).getDefaultsList());
            }

            public Edition getMaximumEdition() {
                return ((FeatureSetDefaults) this.instance).getMaximumEdition();
            }

            public Edition getMinimumEdition() {
                return ((FeatureSetDefaults) this.instance).getMinimumEdition();
            }

            public boolean hasMaximumEdition() {
                return ((FeatureSetDefaults) this.instance).hasMaximumEdition();
            }

            public boolean hasMinimumEdition() {
                return ((FeatureSetDefaults) this.instance).hasMinimumEdition();
            }

            public Builder removeDefaults(int i) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i2 = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.s(i);
                return this;
            }

            public Builder setDefaults(int i, FeatureSetEditionDefault.Builder builder) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                FeatureSetEditionDefault featureSetEditionDefaultBuild = builder.build();
                int i2 = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.t(i, featureSetEditionDefaultBuild);
                return this;
            }

            public Builder setMaximumEdition(Edition edition) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.u(edition);
                return this;
            }

            public Builder setMinimumEdition(Edition edition) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.v(edition);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addDefaults(int i, FeatureSetEditionDefault featureSetEditionDefault) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i2 = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.m(i, featureSetEditionDefault);
                return this;
            }

            public Builder setDefaults(int i, FeatureSetEditionDefault featureSetEditionDefault) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i2 = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.t(i, featureSetEditionDefault);
                return this;
            }

            public Builder addDefaults(FeatureSetEditionDefault featureSetEditionDefault) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                int i = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.n(featureSetEditionDefault);
                return this;
            }

            public Builder addDefaults(int i, FeatureSetEditionDefault.Builder builder) {
                copyOnWrite();
                FeatureSetDefaults featureSetDefaults = (FeatureSetDefaults) this.instance;
                FeatureSetEditionDefault featureSetEditionDefaultBuild = builder.build();
                int i2 = FeatureSetDefaults.DEFAULTS_FIELD_NUMBER;
                featureSetDefaults.m(i, featureSetEditionDefaultBuild);
                return this;
            }
        }

        public static Builder newBuilder(FeatureSetDefaults featureSetDefaults) {
            return DEFAULT_INSTANCE.createBuilder(featureSetDefaults);
        }

        public static FeatureSetDefaults parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FeatureSetDefaults parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FeatureSetDefaults parseFrom(ByteString byteString) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FeatureSetDefaults parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FeatureSetDefaults parseFrom(byte[] bArr) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FeatureSetDefaults parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FeatureSetDefaults parseFrom(InputStream inputStream) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FeatureSetDefaults parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FeatureSetDefaults parseFrom(CodedInputStream codedInputStream) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FeatureSetDefaults parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSetDefaults) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FieldOptions extends GeneratedMessageLite.ExtendableMessage<FieldOptions, Builder> implements FieldOptionsOrBuilder {
        public static final int CTYPE_FIELD_NUMBER = 1;
        public static final int DEBUG_REDACT_FIELD_NUMBER = 16;
        private static final FieldOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 3;
        public static final int EDITION_DEFAULTS_FIELD_NUMBER = 20;
        public static final int FEATURES_FIELD_NUMBER = 21;
        public static final int FEATURE_SUPPORT_FIELD_NUMBER = 22;
        public static final int JSTYPE_FIELD_NUMBER = 6;
        public static final int LAZY_FIELD_NUMBER = 5;
        public static final int PACKED_FIELD_NUMBER = 2;
        private static volatile Parser<FieldOptions> PARSER = null;
        public static final int RETENTION_FIELD_NUMBER = 17;
        public static final int TARGETS_FIELD_NUMBER = 19;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        public static final int UNVERIFIED_LAZY_FIELD_NUMBER = 15;
        public static final int WEAK_FIELD_NUMBER = 10;
        private static final Internal.IntListAdapter.IntConverter<OptionTargetType> targets_converter_ = new u0();
        private int bitField0_;
        private int ctype_;
        private boolean debugRedact_;
        private boolean deprecated_;
        private FeatureSupport featureSupport_;
        private FeatureSet features_;
        private int jstype_;
        private boolean lazy_;
        private boolean packed_;
        private int retention_;
        private boolean unverifiedLazy_;
        private boolean weak_;
        private byte memoizedIsInitialized = 2;
        private Internal.IntList targets_ = GeneratedMessageLite.emptyIntList();
        private Internal.ProtobufList<EditionDefault> editionDefaults_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface EditionDefaultOrBuilder extends MessageLiteOrBuilder {
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface FeatureSupportOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            FieldOptions fieldOptions = new FieldOptions();
            DEFAULT_INSTANCE = fieldOptions;
            GeneratedMessageLite.registerDefaultInstance(FieldOptions.class, fieldOptions);
        }

        private FieldOptions() {
        }

        public static FieldOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static FieldOptions parseDelimitedFrom(InputStream inputStream) {
            return (FieldOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FieldOptions parseFrom(ByteBuffer byteBuffer) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FieldOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A() {
            this.featureSupport_ = null;
            this.bitField0_ &= -1025;
        }

        public final void B() {
            this.features_ = null;
            this.bitField0_ &= -513;
        }

        public final void C() {
            this.bitField0_ &= -5;
            this.jstype_ = 0;
        }

        public final void D() {
            this.bitField0_ &= -9;
            this.lazy_ = false;
        }

        public final void E() {
            this.bitField0_ &= -3;
            this.packed_ = false;
        }

        public final void F() {
            this.bitField0_ &= -257;
            this.retention_ = 0;
        }

        public final void G() {
            this.targets_ = GeneratedMessageLite.emptyIntList();
        }

        public final void H() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void I() {
            this.bitField0_ &= -17;
            this.unverifiedLazy_ = false;
        }

        public final void J() {
            this.bitField0_ &= -65;
            this.weak_ = false;
        }

        public final void K() {
            Internal.ProtobufList<EditionDefault> protobufList = this.editionDefaults_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.editionDefaults_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void L() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void M(FeatureSupport featureSupport) {
            featureSupport.getClass();
            FeatureSupport featureSupport2 = this.featureSupport_;
            if (featureSupport2 == null || featureSupport2 == FeatureSupport.getDefaultInstance()) {
                this.featureSupport_ = featureSupport;
            } else {
                this.featureSupport_ = FeatureSupport.newBuilder(this.featureSupport_).mergeFrom(featureSupport).buildPartial();
            }
            this.bitField0_ |= 1024;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void N(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 512;
        }

        public final void O(int i) {
            K();
            this.editionDefaults_.remove(i);
        }

        public final void P(int i) {
            L();
            this.uninterpretedOption_.remove(i);
        }

        public final void Q(CType cType) {
            this.ctype_ = cType.getNumber();
            this.bitField0_ |= 1;
        }

        public final void R(boolean z) {
            this.bitField0_ |= 128;
            this.debugRedact_ = z;
        }

        public final void S(boolean z) {
            this.bitField0_ |= 32;
            this.deprecated_ = z;
        }

        public final void T(int i, EditionDefault editionDefault) {
            editionDefault.getClass();
            K();
            this.editionDefaults_.set(i, editionDefault);
        }

        public final void U(FeatureSupport featureSupport) {
            featureSupport.getClass();
            this.featureSupport_ = featureSupport;
            this.bitField0_ |= 1024;
        }

        public final void V(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 512;
        }

        public final void W(JSType jSType) {
            this.jstype_ = jSType.getNumber();
            this.bitField0_ |= 4;
        }

        public final void X(boolean z) {
            this.bitField0_ |= 8;
            this.lazy_ = z;
        }

        public final void Y(boolean z) {
            this.bitField0_ |= 2;
            this.packed_ = z;
        }

        public final void Z(OptionRetention optionRetention) {
            this.retention_ = optionRetention.getNumber();
            this.bitField0_ |= 256;
        }

        public final void a0(int i, OptionTargetType optionTargetType) {
            optionTargetType.getClass();
            Internal.IntList intList = this.targets_;
            if (!intList.isModifiable()) {
                this.targets_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.targets_.b(i, optionTargetType.getNumber());
        }

        public final void b0(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            L();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        public final void c0(boolean z) {
            this.bitField0_ |= 16;
            this.unverifiedLazy_ = z;
        }

        public final void d0(boolean z) {
            this.bitField0_ |= 64;
            this.weak_ = z;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FieldOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u000e\u0000\u0001\u0001ϧ\u000e\u0000\u0003\u0002\u0001᠌\u0000\u0002ဇ\u0001\u0003ဇ\u0005\u0005ဇ\u0003\u0006᠌\u0002\nဇ\u0006\u000fဇ\u0004\u0010ဇ\u0007\u0011᠌\b\u0013ࠞ\u0014\u001b\u0015ᐉ\t\u0016ဉ\nϧЛ", new Object[]{"bitField0_", "ctype_", CType.internalGetVerifier(), "packed_", "deprecated_", "lazy_", "jstype_", JSType.internalGetVerifier(), "weak_", "unverifiedLazy_", "debugRedact_", "retention_", OptionRetention.internalGetVerifier(), "targets_", OptionTargetType.internalGetVerifier(), "editionDefaults_", EditionDefault.class, "features_", "featureSupport_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FieldOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FieldOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public CType getCtype() {
            CType cTypeForNumber = CType.forNumber(this.ctype_);
            return cTypeForNumber == null ? CType.STRING : cTypeForNumber;
        }

        public boolean getDebugRedact() {
            return this.debugRedact_;
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        public EditionDefault getEditionDefaults(int i) {
            return this.editionDefaults_.get(i);
        }

        public int getEditionDefaultsCount() {
            return this.editionDefaults_.size();
        }

        public List<EditionDefault> getEditionDefaultsList() {
            return this.editionDefaults_;
        }

        public EditionDefaultOrBuilder getEditionDefaultsOrBuilder(int i) {
            return this.editionDefaults_.get(i);
        }

        public List<? extends EditionDefaultOrBuilder> getEditionDefaultsOrBuilderList() {
            return this.editionDefaults_;
        }

        public FeatureSupport getFeatureSupport() {
            FeatureSupport featureSupport = this.featureSupport_;
            return featureSupport == null ? FeatureSupport.getDefaultInstance() : featureSupport;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public JSType getJstype() {
            JSType jSTypeForNumber = JSType.forNumber(this.jstype_);
            return jSTypeForNumber == null ? JSType.JS_NORMAL : jSTypeForNumber;
        }

        public boolean getLazy() {
            return this.lazy_;
        }

        public boolean getPacked() {
            return this.packed_;
        }

        public OptionRetention getRetention() {
            OptionRetention optionRetentionForNumber = OptionRetention.forNumber(this.retention_);
            return optionRetentionForNumber == null ? OptionRetention.RETENTION_UNKNOWN : optionRetentionForNumber;
        }

        public OptionTargetType getTargets(int i) {
            OptionTargetType optionTargetTypeForNumber = OptionTargetType.forNumber(this.targets_.getInt(i));
            return optionTargetTypeForNumber == null ? OptionTargetType.TARGET_TYPE_UNKNOWN : optionTargetTypeForNumber;
        }

        public int getTargetsCount() {
            return this.targets_.size();
        }

        public List<OptionTargetType> getTargetsList() {
            return new Internal.IntListAdapter(this.targets_, targets_converter_);
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean getUnverifiedLazy() {
            return this.unverifiedLazy_;
        }

        public boolean getWeak() {
            return this.weak_;
        }

        public boolean hasCtype() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasDebugRedact() {
            return (this.bitField0_ & 128) != 0;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasFeatureSupport() {
            return (this.bitField0_ & 1024) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 512) != 0;
        }

        public boolean hasJstype() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasLazy() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasPacked() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasRetention() {
            return (this.bitField0_ & 256) != 0;
        }

        public boolean hasUnverifiedLazy() {
            return (this.bitField0_ & 16) != 0;
        }

        public boolean hasWeak() {
            return (this.bitField0_ & 64) != 0;
        }

        public final void o(Iterable iterable) {
            K();
            AbstractMessageLite.addAll(iterable, this.editionDefaults_);
        }

        public final void p(Iterable iterable) {
            Internal.IntList intList = this.targets_;
            if (!intList.isModifiable()) {
                this.targets_ = GeneratedMessageLite.mutableCopy(intList);
            }
            Iterator it = iterable.iterator();
            while (it.hasNext()) {
                this.targets_.c(((OptionTargetType) it.next()).getNumber());
            }
        }

        public final void q(Iterable iterable) {
            L();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void r(int i, EditionDefault editionDefault) {
            editionDefault.getClass();
            K();
            this.editionDefaults_.add(i, editionDefault);
        }

        public final void s(EditionDefault editionDefault) {
            editionDefault.getClass();
            K();
            this.editionDefaults_.add(editionDefault);
        }

        public final void t(OptionTargetType optionTargetType) {
            optionTargetType.getClass();
            Internal.IntList intList = this.targets_;
            if (!intList.isModifiable()) {
                this.targets_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.targets_.c(optionTargetType.getNumber());
        }

        public final void u(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            L();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void v(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            L();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void w() {
            this.bitField0_ &= -2;
            this.ctype_ = 0;
        }

        public final void x() {
            this.bitField0_ &= -129;
            this.debugRedact_ = false;
        }

        public final void y() {
            this.bitField0_ &= -33;
            this.deprecated_ = false;
        }

        public final void z() {
            this.editionDefaults_ = GeneratedMessageLite.emptyProtobufList();
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class EditionDefault extends GeneratedMessageLite<EditionDefault, Builder> implements EditionDefaultOrBuilder {
            private static final EditionDefault DEFAULT_INSTANCE;
            public static final int EDITION_FIELD_NUMBER = 3;
            private static volatile Parser<EditionDefault> PARSER = null;
            public static final int VALUE_FIELD_NUMBER = 2;
            private int bitField0_;
            private int edition_;
            private String value_ = "";

            static {
                EditionDefault editionDefault = new EditionDefault();
                DEFAULT_INSTANCE = editionDefault;
                GeneratedMessageLite.registerDefaultInstance(EditionDefault.class, editionDefault);
            }

            private EditionDefault() {
            }

            public static EditionDefault getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static EditionDefault parseDelimitedFrom(InputStream inputStream) {
                return (EditionDefault) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static EditionDefault parseFrom(ByteBuffer byteBuffer) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<EditionDefault> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new EditionDefault();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0002\u0003\u0002\u0000\u0000\u0000\u0002ဈ\u0001\u0003᠌\u0000", new Object[]{"bitField0_", "value_", "edition_", Edition.internalGetVerifier()});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<EditionDefault> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (EditionDefault.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public Edition getEdition() {
                Edition editionForNumber = Edition.forNumber(this.edition_);
                return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
            }

            public String getValue() {
                return this.value_;
            }

            public ByteString getValueBytes() {
                return ByteString.copyFromUtf8(this.value_);
            }

            public boolean hasEdition() {
                return (this.bitField0_ & 1) != 0;
            }

            public boolean hasValue() {
                return (this.bitField0_ & 2) != 0;
            }

            public final void l() {
                this.bitField0_ &= -2;
                this.edition_ = 0;
            }

            public final void m() {
                this.bitField0_ &= -3;
                this.value_ = getDefaultInstance().getValue();
            }

            public final void n(Edition edition) {
                this.edition_ = edition.getNumber();
                this.bitField0_ |= 1;
            }

            public final void o(String str) {
                str.getClass();
                this.bitField0_ |= 2;
                this.value_ = str;
            }

            public final void p(ByteString byteString) {
                this.value_ = byteString.toStringUtf8();
                this.bitField0_ |= 2;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<EditionDefault, Builder> implements EditionDefaultOrBuilder {
                private Builder() {
                    super(EditionDefault.DEFAULT_INSTANCE);
                }

                public Builder clearEdition() {
                    copyOnWrite();
                    EditionDefault editionDefault = (EditionDefault) this.instance;
                    int i = EditionDefault.EDITION_FIELD_NUMBER;
                    editionDefault.l();
                    return this;
                }

                public Builder clearValue() {
                    copyOnWrite();
                    EditionDefault editionDefault = (EditionDefault) this.instance;
                    int i = EditionDefault.EDITION_FIELD_NUMBER;
                    editionDefault.m();
                    return this;
                }

                public Edition getEdition() {
                    return ((EditionDefault) this.instance).getEdition();
                }

                public String getValue() {
                    return ((EditionDefault) this.instance).getValue();
                }

                public ByteString getValueBytes() {
                    return ((EditionDefault) this.instance).getValueBytes();
                }

                public boolean hasEdition() {
                    return ((EditionDefault) this.instance).hasEdition();
                }

                public boolean hasValue() {
                    return ((EditionDefault) this.instance).hasValue();
                }

                public Builder setEdition(Edition edition) {
                    copyOnWrite();
                    EditionDefault editionDefault = (EditionDefault) this.instance;
                    int i = EditionDefault.EDITION_FIELD_NUMBER;
                    editionDefault.n(edition);
                    return this;
                }

                public Builder setValue(String str) {
                    copyOnWrite();
                    EditionDefault editionDefault = (EditionDefault) this.instance;
                    int i = EditionDefault.EDITION_FIELD_NUMBER;
                    editionDefault.o(str);
                    return this;
                }

                public Builder setValueBytes(ByteString byteString) {
                    copyOnWrite();
                    EditionDefault editionDefault = (EditionDefault) this.instance;
                    int i = EditionDefault.EDITION_FIELD_NUMBER;
                    editionDefault.p(byteString);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(EditionDefault editionDefault) {
                return DEFAULT_INSTANCE.createBuilder(editionDefault);
            }

            public static EditionDefault parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static EditionDefault parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static EditionDefault parseFrom(ByteString byteString) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static EditionDefault parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static EditionDefault parseFrom(byte[] bArr) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static EditionDefault parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static EditionDefault parseFrom(InputStream inputStream) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static EditionDefault parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static EditionDefault parseFrom(CodedInputStream codedInputStream) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static EditionDefault parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (EditionDefault) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class FeatureSupport extends GeneratedMessageLite<FeatureSupport, Builder> implements FeatureSupportOrBuilder {
            private static final FeatureSupport DEFAULT_INSTANCE;
            public static final int DEPRECATION_WARNING_FIELD_NUMBER = 3;
            public static final int EDITION_DEPRECATED_FIELD_NUMBER = 2;
            public static final int EDITION_INTRODUCED_FIELD_NUMBER = 1;
            public static final int EDITION_REMOVED_FIELD_NUMBER = 4;
            private static volatile Parser<FeatureSupport> PARSER;
            private int bitField0_;
            private String deprecationWarning_ = "";
            private int editionDeprecated_;
            private int editionIntroduced_;
            private int editionRemoved_;

            static {
                FeatureSupport featureSupport = new FeatureSupport();
                DEFAULT_INSTANCE = featureSupport;
                GeneratedMessageLite.registerDefaultInstance(FeatureSupport.class, featureSupport);
            }

            private FeatureSupport() {
            }

            public static FeatureSupport getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static FeatureSupport parseDelimitedFrom(InputStream inputStream) {
                return (FeatureSupport) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static FeatureSupport parseFrom(ByteBuffer byteBuffer) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<FeatureSupport> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new FeatureSupport();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0004\u0000\u0001\u0001\u0004\u0004\u0000\u0000\u0000\u0001᠌\u0000\u0002᠌\u0001\u0003ဈ\u0002\u0004᠌\u0003", new Object[]{"bitField0_", "editionIntroduced_", Edition.internalGetVerifier(), "editionDeprecated_", Edition.internalGetVerifier(), "deprecationWarning_", "editionRemoved_", Edition.internalGetVerifier()});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<FeatureSupport> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (FeatureSupport.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public String getDeprecationWarning() {
                return this.deprecationWarning_;
            }

            public ByteString getDeprecationWarningBytes() {
                return ByteString.copyFromUtf8(this.deprecationWarning_);
            }

            public Edition getEditionDeprecated() {
                Edition editionForNumber = Edition.forNumber(this.editionDeprecated_);
                return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
            }

            public Edition getEditionIntroduced() {
                Edition editionForNumber = Edition.forNumber(this.editionIntroduced_);
                return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
            }

            public Edition getEditionRemoved() {
                Edition editionForNumber = Edition.forNumber(this.editionRemoved_);
                return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
            }

            public boolean hasDeprecationWarning() {
                return (this.bitField0_ & 4) != 0;
            }

            public boolean hasEditionDeprecated() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasEditionIntroduced() {
                return (this.bitField0_ & 1) != 0;
            }

            public boolean hasEditionRemoved() {
                return (this.bitField0_ & 8) != 0;
            }

            public final void l() {
                this.bitField0_ &= -5;
                this.deprecationWarning_ = getDefaultInstance().getDeprecationWarning();
            }

            public final void m() {
                this.bitField0_ &= -3;
                this.editionDeprecated_ = 0;
            }

            public final void n() {
                this.bitField0_ &= -2;
                this.editionIntroduced_ = 0;
            }

            public final void o() {
                this.bitField0_ &= -9;
                this.editionRemoved_ = 0;
            }

            public final void p(String str) {
                str.getClass();
                this.bitField0_ |= 4;
                this.deprecationWarning_ = str;
            }

            public final void q(ByteString byteString) {
                this.deprecationWarning_ = byteString.toStringUtf8();
                this.bitField0_ |= 4;
            }

            public final void r(Edition edition) {
                this.editionDeprecated_ = edition.getNumber();
                this.bitField0_ |= 2;
            }

            public final void s(Edition edition) {
                this.editionIntroduced_ = edition.getNumber();
                this.bitField0_ |= 1;
            }

            public final void t(Edition edition) {
                this.editionRemoved_ = edition.getNumber();
                this.bitField0_ |= 8;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<FeatureSupport, Builder> implements FeatureSupportOrBuilder {
                private Builder() {
                    super(FeatureSupport.DEFAULT_INSTANCE);
                }

                public Builder clearDeprecationWarning() {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.l();
                    return this;
                }

                public Builder clearEditionDeprecated() {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.m();
                    return this;
                }

                public Builder clearEditionIntroduced() {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.n();
                    return this;
                }

                public Builder clearEditionRemoved() {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.o();
                    return this;
                }

                public String getDeprecationWarning() {
                    return ((FeatureSupport) this.instance).getDeprecationWarning();
                }

                public ByteString getDeprecationWarningBytes() {
                    return ((FeatureSupport) this.instance).getDeprecationWarningBytes();
                }

                public Edition getEditionDeprecated() {
                    return ((FeatureSupport) this.instance).getEditionDeprecated();
                }

                public Edition getEditionIntroduced() {
                    return ((FeatureSupport) this.instance).getEditionIntroduced();
                }

                public Edition getEditionRemoved() {
                    return ((FeatureSupport) this.instance).getEditionRemoved();
                }

                public boolean hasDeprecationWarning() {
                    return ((FeatureSupport) this.instance).hasDeprecationWarning();
                }

                public boolean hasEditionDeprecated() {
                    return ((FeatureSupport) this.instance).hasEditionDeprecated();
                }

                public boolean hasEditionIntroduced() {
                    return ((FeatureSupport) this.instance).hasEditionIntroduced();
                }

                public boolean hasEditionRemoved() {
                    return ((FeatureSupport) this.instance).hasEditionRemoved();
                }

                public Builder setDeprecationWarning(String str) {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.p(str);
                    return this;
                }

                public Builder setDeprecationWarningBytes(ByteString byteString) {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.q(byteString);
                    return this;
                }

                public Builder setEditionDeprecated(Edition edition) {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.r(edition);
                    return this;
                }

                public Builder setEditionIntroduced(Edition edition) {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.s(edition);
                    return this;
                }

                public Builder setEditionRemoved(Edition edition) {
                    copyOnWrite();
                    FeatureSupport featureSupport = (FeatureSupport) this.instance;
                    int i = FeatureSupport.EDITION_INTRODUCED_FIELD_NUMBER;
                    featureSupport.t(edition);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(FeatureSupport featureSupport) {
                return DEFAULT_INSTANCE.createBuilder(featureSupport);
            }

            public static FeatureSupport parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static FeatureSupport parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static FeatureSupport parseFrom(ByteString byteString) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static FeatureSupport parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static FeatureSupport parseFrom(byte[] bArr) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static FeatureSupport parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static FeatureSupport parseFrom(InputStream inputStream) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static FeatureSupport parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static FeatureSupport parseFrom(CodedInputStream codedInputStream) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static FeatureSupport parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (FeatureSupport) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<FieldOptions, Builder> implements FieldOptionsOrBuilder {
            private Builder() {
                super(FieldOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllEditionDefaults(Iterable<? extends EditionDefault> iterable) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.o(iterable);
                return this;
            }

            public Builder addAllTargets(Iterable<? extends OptionTargetType> iterable) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.p(iterable);
                return this;
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.q(iterable);
                return this;
            }

            public Builder addEditionDefaults(EditionDefault.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                EditionDefault editionDefaultBuild = builder.build();
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.s(editionDefaultBuild);
                return this;
            }

            public Builder addTargets(OptionTargetType optionTargetType) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.t(optionTargetType);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.v(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearCtype() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.w();
                return this;
            }

            public Builder clearDebugRedact() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.x();
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.y();
                return this;
            }

            public Builder clearEditionDefaults() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.z();
                return this;
            }

            public Builder clearFeatureSupport() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.A();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.B();
                return this;
            }

            public Builder clearJstype() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.C();
                return this;
            }

            public Builder clearLazy() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.D();
                return this;
            }

            public Builder clearPacked() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.E();
                return this;
            }

            public Builder clearRetention() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.F();
                return this;
            }

            public Builder clearTargets() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.G();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.H();
                return this;
            }

            public Builder clearUnverifiedLazy() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.I();
                return this;
            }

            public Builder clearWeak() {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.J();
                return this;
            }

            public CType getCtype() {
                return ((FieldOptions) this.instance).getCtype();
            }

            public boolean getDebugRedact() {
                return ((FieldOptions) this.instance).getDebugRedact();
            }

            public boolean getDeprecated() {
                return ((FieldOptions) this.instance).getDeprecated();
            }

            public EditionDefault getEditionDefaults(int i) {
                return ((FieldOptions) this.instance).getEditionDefaults(i);
            }

            public int getEditionDefaultsCount() {
                return ((FieldOptions) this.instance).getEditionDefaultsCount();
            }

            public List<EditionDefault> getEditionDefaultsList() {
                return Collections.unmodifiableList(((FieldOptions) this.instance).getEditionDefaultsList());
            }

            public FeatureSupport getFeatureSupport() {
                return ((FieldOptions) this.instance).getFeatureSupport();
            }

            public FeatureSet getFeatures() {
                return ((FieldOptions) this.instance).getFeatures();
            }

            public JSType getJstype() {
                return ((FieldOptions) this.instance).getJstype();
            }

            public boolean getLazy() {
                return ((FieldOptions) this.instance).getLazy();
            }

            public boolean getPacked() {
                return ((FieldOptions) this.instance).getPacked();
            }

            public OptionRetention getRetention() {
                return ((FieldOptions) this.instance).getRetention();
            }

            public OptionTargetType getTargets(int i) {
                return ((FieldOptions) this.instance).getTargets(i);
            }

            public int getTargetsCount() {
                return ((FieldOptions) this.instance).getTargetsCount();
            }

            public List<OptionTargetType> getTargetsList() {
                return ((FieldOptions) this.instance).getTargetsList();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((FieldOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((FieldOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((FieldOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean getUnverifiedLazy() {
                return ((FieldOptions) this.instance).getUnverifiedLazy();
            }

            public boolean getWeak() {
                return ((FieldOptions) this.instance).getWeak();
            }

            public boolean hasCtype() {
                return ((FieldOptions) this.instance).hasCtype();
            }

            public boolean hasDebugRedact() {
                return ((FieldOptions) this.instance).hasDebugRedact();
            }

            public boolean hasDeprecated() {
                return ((FieldOptions) this.instance).hasDeprecated();
            }

            public boolean hasFeatureSupport() {
                return ((FieldOptions) this.instance).hasFeatureSupport();
            }

            public boolean hasFeatures() {
                return ((FieldOptions) this.instance).hasFeatures();
            }

            public boolean hasJstype() {
                return ((FieldOptions) this.instance).hasJstype();
            }

            public boolean hasLazy() {
                return ((FieldOptions) this.instance).hasLazy();
            }

            public boolean hasPacked() {
                return ((FieldOptions) this.instance).hasPacked();
            }

            public boolean hasRetention() {
                return ((FieldOptions) this.instance).hasRetention();
            }

            public boolean hasUnverifiedLazy() {
                return ((FieldOptions) this.instance).hasUnverifiedLazy();
            }

            public boolean hasWeak() {
                return ((FieldOptions) this.instance).hasWeak();
            }

            public Builder mergeFeatureSupport(FeatureSupport featureSupport) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.M(featureSupport);
                return this;
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.N(featureSet);
                return this;
            }

            public Builder removeEditionDefaults(int i) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.O(i);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.P(i);
                return this;
            }

            public Builder setCtype(CType cType) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.Q(cType);
                return this;
            }

            public Builder setDebugRedact(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.R(z);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.S(z);
                return this;
            }

            public Builder setEditionDefaults(int i, EditionDefault.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                EditionDefault editionDefaultBuild = builder.build();
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.T(i, editionDefaultBuild);
                return this;
            }

            public Builder setFeatureSupport(FeatureSupport.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                FeatureSupport featureSupportBuild = builder.build();
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.U(featureSupportBuild);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.V(featureSet);
                return this;
            }

            public Builder setJstype(JSType jSType) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.W(jSType);
                return this;
            }

            public Builder setLazy(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.X(z);
                return this;
            }

            public Builder setPacked(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.Y(z);
                return this;
            }

            public Builder setRetention(OptionRetention optionRetention) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.Z(optionRetention);
                return this;
            }

            public Builder setTargets(int i, OptionTargetType optionTargetType) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.a0(i, optionTargetType);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.b0(i, uninterpretedOptionBuild);
                return this;
            }

            public Builder setUnverifiedLazy(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.c0(z);
                return this;
            }

            public Builder setWeak(boolean z) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.d0(z);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addEditionDefaults(int i, EditionDefault editionDefault) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.r(i, editionDefault);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.u(i, uninterpretedOption);
                return this;
            }

            public Builder setEditionDefaults(int i, EditionDefault editionDefault) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.T(i, editionDefault);
                return this;
            }

            public Builder setFeatureSupport(FeatureSupport featureSupport) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.U(featureSupport);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.V(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.b0(i, uninterpretedOption);
                return this;
            }

            public Builder addEditionDefaults(EditionDefault editionDefault) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.s(editionDefault);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                int i = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.v(uninterpretedOption);
                return this;
            }

            public Builder addEditionDefaults(int i, EditionDefault.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                EditionDefault editionDefaultBuild = builder.build();
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.r(i, editionDefaultBuild);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                FieldOptions fieldOptions = (FieldOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = FieldOptions.CTYPE_FIELD_NUMBER;
                fieldOptions.u(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum CType implements Internal.EnumLite {
            STRING(0),
            CORD(1),
            STRING_PIECE(2);

            public static final int CORD_VALUE = 1;
            public static final int STRING_PIECE_VALUE = 2;
            public static final int STRING_VALUE = 0;
            public static final v0 b = new v0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            CType(int i) {
                this.a = i;
            }

            public static CType forNumber(int i) {
                if (i == 0) {
                    return STRING;
                }
                if (i == 1) {
                    return CORD;
                }
                if (i != 2) {
                    return null;
                }
                return STRING_PIECE;
            }

            public static Internal.EnumLiteMap<CType> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return w0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static CType valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum JSType implements Internal.EnumLite {
            JS_NORMAL(0),
            JS_STRING(1),
            JS_NUMBER(2);

            public static final int JS_NORMAL_VALUE = 0;
            public static final int JS_NUMBER_VALUE = 2;
            public static final int JS_STRING_VALUE = 1;
            public static final x0 b = new x0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            JSType(int i) {
                this.a = i;
            }

            public static JSType forNumber(int i) {
                if (i == 0) {
                    return JS_NORMAL;
                }
                if (i == 1) {
                    return JS_STRING;
                }
                if (i != 2) {
                    return null;
                }
                return JS_NUMBER;
            }

            public static Internal.EnumLiteMap<JSType> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return y0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static JSType valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum OptionRetention implements Internal.EnumLite {
            RETENTION_UNKNOWN(0),
            RETENTION_RUNTIME(1),
            RETENTION_SOURCE(2);

            public static final int RETENTION_RUNTIME_VALUE = 1;
            public static final int RETENTION_SOURCE_VALUE = 2;
            public static final int RETENTION_UNKNOWN_VALUE = 0;
            public static final z0 b = new z0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            OptionRetention(int i) {
                this.a = i;
            }

            public static OptionRetention forNumber(int i) {
                if (i == 0) {
                    return RETENTION_UNKNOWN;
                }
                if (i == 1) {
                    return RETENTION_RUNTIME;
                }
                if (i != 2) {
                    return null;
                }
                return RETENTION_SOURCE;
            }

            public static Internal.EnumLiteMap<OptionRetention> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return a1.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static OptionRetention valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum OptionTargetType implements Internal.EnumLite {
            TARGET_TYPE_UNKNOWN(0),
            TARGET_TYPE_FILE(1),
            TARGET_TYPE_EXTENSION_RANGE(2),
            TARGET_TYPE_MESSAGE(3),
            TARGET_TYPE_FIELD(4),
            TARGET_TYPE_ONEOF(5),
            TARGET_TYPE_ENUM(6),
            TARGET_TYPE_ENUM_ENTRY(7),
            TARGET_TYPE_SERVICE(8),
            TARGET_TYPE_METHOD(9);

            public static final int TARGET_TYPE_ENUM_ENTRY_VALUE = 7;
            public static final int TARGET_TYPE_ENUM_VALUE = 6;
            public static final int TARGET_TYPE_EXTENSION_RANGE_VALUE = 2;
            public static final int TARGET_TYPE_FIELD_VALUE = 4;
            public static final int TARGET_TYPE_FILE_VALUE = 1;
            public static final int TARGET_TYPE_MESSAGE_VALUE = 3;
            public static final int TARGET_TYPE_METHOD_VALUE = 9;
            public static final int TARGET_TYPE_ONEOF_VALUE = 5;
            public static final int TARGET_TYPE_SERVICE_VALUE = 8;
            public static final int TARGET_TYPE_UNKNOWN_VALUE = 0;
            public static final b1 b = new b1();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            OptionTargetType(int i) {
                this.a = i;
            }

            public static OptionTargetType forNumber(int i) {
                switch (i) {
                    case 0:
                        return TARGET_TYPE_UNKNOWN;
                    case 1:
                        return TARGET_TYPE_FILE;
                    case 2:
                        return TARGET_TYPE_EXTENSION_RANGE;
                    case 3:
                        return TARGET_TYPE_MESSAGE;
                    case 4:
                        return TARGET_TYPE_FIELD;
                    case 5:
                        return TARGET_TYPE_ONEOF;
                    case 6:
                        return TARGET_TYPE_ENUM;
                    case 7:
                        return TARGET_TYPE_ENUM_ENTRY;
                    case 8:
                        return TARGET_TYPE_SERVICE;
                    case 9:
                        return TARGET_TYPE_METHOD;
                    default:
                        return null;
                }
            }

            public static Internal.EnumLiteMap<OptionTargetType> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return c1.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static OptionTargetType valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(FieldOptions fieldOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(fieldOptions);
        }

        public static FieldOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FieldOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FieldOptions parseFrom(ByteString byteString) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FieldOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FieldOptions parseFrom(byte[] bArr) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FieldOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FieldOptions parseFrom(InputStream inputStream) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FieldOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FieldOptions parseFrom(CodedInputStream codedInputStream) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FieldOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class GeneratedCodeInfo extends GeneratedMessageLite<GeneratedCodeInfo, Builder> implements GeneratedCodeInfoOrBuilder {
        public static final int ANNOTATION_FIELD_NUMBER = 1;
        private static final GeneratedCodeInfo DEFAULT_INSTANCE;
        private static volatile Parser<GeneratedCodeInfo> PARSER;
        private Internal.ProtobufList<Annotation> annotation_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface AnnotationOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            GeneratedCodeInfo generatedCodeInfo = new GeneratedCodeInfo();
            DEFAULT_INSTANCE = generatedCodeInfo;
            GeneratedMessageLite.registerDefaultInstance(GeneratedCodeInfo.class, generatedCodeInfo);
        }

        private GeneratedCodeInfo() {
        }

        public static GeneratedCodeInfo getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static GeneratedCodeInfo parseDelimitedFrom(InputStream inputStream) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static GeneratedCodeInfo parseFrom(ByteBuffer byteBuffer) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<GeneratedCodeInfo> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = z.a[methodToInvoke.ordinal()];
            int i2 = 0;
            switch (i) {
                case 1:
                    return new GeneratedCodeInfo();
                case 2:
                    return new Builder(i2);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0001\u0000\u0000\u0001\u0001\u0001\u0000\u0001\u0000\u0001\u001b", new Object[]{"annotation_", Annotation.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<GeneratedCodeInfo> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (GeneratedCodeInfo.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return (byte) 1;
                default:
                    kq0.g();
                case 7:
                    return null;
            }
        }

        public Annotation getAnnotation(int i) {
            return this.annotation_.get(i);
        }

        public int getAnnotationCount() {
            return this.annotation_.size();
        }

        public List<Annotation> getAnnotationList() {
            return this.annotation_;
        }

        public AnnotationOrBuilder getAnnotationOrBuilder(int i) {
            return this.annotation_.get(i);
        }

        public List<? extends AnnotationOrBuilder> getAnnotationOrBuilderList() {
            return this.annotation_;
        }

        public final void l(Iterable iterable) {
            p();
            AbstractMessageLite.addAll(iterable, this.annotation_);
        }

        public final void m(int i, Annotation annotation) {
            annotation.getClass();
            p();
            this.annotation_.add(i, annotation);
        }

        public final void n(Annotation annotation) {
            annotation.getClass();
            p();
            this.annotation_.add(annotation);
        }

        public final void o() {
            this.annotation_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void p() {
            Internal.ProtobufList<Annotation> protobufList = this.annotation_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.annotation_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void q(int i) {
            p();
            this.annotation_.remove(i);
        }

        public final void r(int i, Annotation annotation) {
            annotation.getClass();
            p();
            this.annotation_.set(i, annotation);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Annotation extends GeneratedMessageLite<Annotation, Builder> implements AnnotationOrBuilder {
            public static final int BEGIN_FIELD_NUMBER = 3;
            private static final Annotation DEFAULT_INSTANCE;
            public static final int END_FIELD_NUMBER = 4;
            private static volatile Parser<Annotation> PARSER = null;
            public static final int PATH_FIELD_NUMBER = 1;
            public static final int SEMANTIC_FIELD_NUMBER = 5;
            public static final int SOURCE_FILE_FIELD_NUMBER = 2;
            private int begin_;
            private int bitField0_;
            private int end_;
            private int semantic_;
            private int pathMemoizedSerializedSize = -1;
            private Internal.IntList path_ = GeneratedMessageLite.emptyIntList();
            private String sourceFile_ = "";

            static {
                Annotation annotation = new Annotation();
                DEFAULT_INSTANCE = annotation;
                GeneratedMessageLite.registerDefaultInstance(Annotation.class, annotation);
            }

            private Annotation() {
            }

            public static Annotation getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static Annotation parseDelimitedFrom(InputStream inputStream) {
                return (Annotation) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Annotation parseFrom(ByteBuffer byteBuffer) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<Annotation> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new Annotation();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0001\u0005\u0005\u0000\u0001\u0000\u0001'\u0002ဈ\u0000\u0003င\u0001\u0004င\u0002\u0005᠌\u0003", new Object[]{"bitField0_", "path_", "sourceFile_", "begin_", "end_", "semantic_", Semantic.internalGetVerifier()});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<Annotation> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (Annotation.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public int getBegin() {
                return this.begin_;
            }

            public int getEnd() {
                return this.end_;
            }

            public int getPath(int i) {
                return this.path_.getInt(i);
            }

            public int getPathCount() {
                return this.path_.size();
            }

            public List<Integer> getPathList() {
                return this.path_;
            }

            public Semantic getSemantic() {
                Semantic semanticForNumber = Semantic.forNumber(this.semantic_);
                return semanticForNumber == null ? Semantic.NONE : semanticForNumber;
            }

            public String getSourceFile() {
                return this.sourceFile_;
            }

            public ByteString getSourceFileBytes() {
                return ByteString.copyFromUtf8(this.sourceFile_);
            }

            public boolean hasBegin() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasEnd() {
                return (this.bitField0_ & 4) != 0;
            }

            public boolean hasSemantic() {
                return (this.bitField0_ & 8) != 0;
            }

            public boolean hasSourceFile() {
                return (this.bitField0_ & 1) != 0;
            }

            public final void l(Iterable iterable) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                AbstractMessageLite.addAll(iterable, this.path_);
            }

            public final void m(int i) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.path_.c(i);
            }

            public final void n() {
                this.bitField0_ &= -3;
                this.begin_ = 0;
            }

            public final void o() {
                this.bitField0_ &= -5;
                this.end_ = 0;
            }

            public final void p() {
                this.path_ = GeneratedMessageLite.emptyIntList();
            }

            public final void q() {
                this.bitField0_ &= -9;
                this.semantic_ = 0;
            }

            public final void r() {
                this.bitField0_ &= -2;
                this.sourceFile_ = getDefaultInstance().getSourceFile();
            }

            public final void s(int i) {
                this.bitField0_ |= 2;
                this.begin_ = i;
            }

            public final void t(int i) {
                this.bitField0_ |= 4;
                this.end_ = i;
            }

            public final void u(int i, int i2) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.path_.b(i, i2);
            }

            public final void v(Semantic semantic) {
                this.semantic_ = semantic.getNumber();
                this.bitField0_ |= 8;
            }

            public final void w(String str) {
                str.getClass();
                this.bitField0_ |= 1;
                this.sourceFile_ = str;
            }

            public final void x(ByteString byteString) {
                this.sourceFile_ = byteString.toStringUtf8();
                this.bitField0_ |= 1;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<Annotation, Builder> implements AnnotationOrBuilder {
                private Builder() {
                    super(Annotation.DEFAULT_INSTANCE);
                }

                public Builder addAllPath(Iterable<? extends Integer> iterable) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.l(iterable);
                    return this;
                }

                public Builder addPath(int i) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i2 = Annotation.PATH_FIELD_NUMBER;
                    annotation.m(i);
                    return this;
                }

                public Builder clearBegin() {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.n();
                    return this;
                }

                public Builder clearEnd() {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.o();
                    return this;
                }

                public Builder clearPath() {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.p();
                    return this;
                }

                public Builder clearSemantic() {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.q();
                    return this;
                }

                public Builder clearSourceFile() {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.r();
                    return this;
                }

                public int getBegin() {
                    return ((Annotation) this.instance).getBegin();
                }

                public int getEnd() {
                    return ((Annotation) this.instance).getEnd();
                }

                public int getPath(int i) {
                    return ((Annotation) this.instance).getPath(i);
                }

                public int getPathCount() {
                    return ((Annotation) this.instance).getPathCount();
                }

                public List<Integer> getPathList() {
                    return Collections.unmodifiableList(((Annotation) this.instance).getPathList());
                }

                public Semantic getSemantic() {
                    return ((Annotation) this.instance).getSemantic();
                }

                public String getSourceFile() {
                    return ((Annotation) this.instance).getSourceFile();
                }

                public ByteString getSourceFileBytes() {
                    return ((Annotation) this.instance).getSourceFileBytes();
                }

                public boolean hasBegin() {
                    return ((Annotation) this.instance).hasBegin();
                }

                public boolean hasEnd() {
                    return ((Annotation) this.instance).hasEnd();
                }

                public boolean hasSemantic() {
                    return ((Annotation) this.instance).hasSemantic();
                }

                public boolean hasSourceFile() {
                    return ((Annotation) this.instance).hasSourceFile();
                }

                public Builder setBegin(int i) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i2 = Annotation.PATH_FIELD_NUMBER;
                    annotation.s(i);
                    return this;
                }

                public Builder setEnd(int i) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i2 = Annotation.PATH_FIELD_NUMBER;
                    annotation.t(i);
                    return this;
                }

                public Builder setPath(int i, int i2) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i3 = Annotation.PATH_FIELD_NUMBER;
                    annotation.u(i, i2);
                    return this;
                }

                public Builder setSemantic(Semantic semantic) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.v(semantic);
                    return this;
                }

                public Builder setSourceFile(String str) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.w(str);
                    return this;
                }

                public Builder setSourceFileBytes(ByteString byteString) {
                    copyOnWrite();
                    Annotation annotation = (Annotation) this.instance;
                    int i = Annotation.PATH_FIELD_NUMBER;
                    annotation.x(byteString);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public enum Semantic implements Internal.EnumLite {
                NONE(0),
                SET(1),
                ALIAS(2);

                public static final int ALIAS_VALUE = 2;
                public static final int NONE_VALUE = 0;
                public static final int SET_VALUE = 1;
                public static final f1 b = new f1();
                public final byte a;

                /* JADX WARN: Multi-variable type inference failed */
                Semantic(int i) {
                    this.a = i;
                }

                public static Semantic forNumber(int i) {
                    if (i == 0) {
                        return NONE;
                    }
                    if (i == 1) {
                        return SET;
                    }
                    if (i != 2) {
                        return null;
                    }
                    return ALIAS;
                }

                public static Internal.EnumLiteMap<Semantic> internalGetValueMap() {
                    return b;
                }

                public static Internal.EnumVerifier internalGetVerifier() {
                    return g1.a;
                }

                @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
                public final int getNumber() {
                    return this.a;
                }

                @Deprecated
                public static Semantic valueOf(int i) {
                    return forNumber(i);
                }
            }

            public static Builder newBuilder(Annotation annotation) {
                return DEFAULT_INSTANCE.createBuilder(annotation);
            }

            public static Annotation parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Annotation parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static Annotation parseFrom(ByteString byteString) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static Annotation parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static Annotation parseFrom(byte[] bArr) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static Annotation parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static Annotation parseFrom(InputStream inputStream) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Annotation parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Annotation parseFrom(CodedInputStream codedInputStream) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static Annotation parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Annotation) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<GeneratedCodeInfo, Builder> implements GeneratedCodeInfoOrBuilder {
            private Builder() {
                super(GeneratedCodeInfo.DEFAULT_INSTANCE);
            }

            public Builder addAllAnnotation(Iterable<? extends Annotation> iterable) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.l(iterable);
                return this;
            }

            public Builder addAnnotation(Annotation.Builder builder) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                Annotation annotationBuild = builder.build();
                int i = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.n(annotationBuild);
                return this;
            }

            public Builder clearAnnotation() {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.o();
                return this;
            }

            public Annotation getAnnotation(int i) {
                return ((GeneratedCodeInfo) this.instance).getAnnotation(i);
            }

            public int getAnnotationCount() {
                return ((GeneratedCodeInfo) this.instance).getAnnotationCount();
            }

            public List<Annotation> getAnnotationList() {
                return Collections.unmodifiableList(((GeneratedCodeInfo) this.instance).getAnnotationList());
            }

            public Builder removeAnnotation(int i) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i2 = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.q(i);
                return this;
            }

            public Builder setAnnotation(int i, Annotation.Builder builder) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                Annotation annotationBuild = builder.build();
                int i2 = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.r(i, annotationBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addAnnotation(int i, Annotation annotation) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i2 = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.m(i, annotation);
                return this;
            }

            public Builder setAnnotation(int i, Annotation annotation) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i2 = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.r(i, annotation);
                return this;
            }

            public Builder addAnnotation(Annotation annotation) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                int i = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.n(annotation);
                return this;
            }

            public Builder addAnnotation(int i, Annotation.Builder builder) {
                copyOnWrite();
                GeneratedCodeInfo generatedCodeInfo = (GeneratedCodeInfo) this.instance;
                Annotation annotationBuild = builder.build();
                int i2 = GeneratedCodeInfo.ANNOTATION_FIELD_NUMBER;
                generatedCodeInfo.m(i, annotationBuild);
                return this;
            }
        }

        public static Builder newBuilder(GeneratedCodeInfo generatedCodeInfo) {
            return DEFAULT_INSTANCE.createBuilder(generatedCodeInfo);
        }

        public static GeneratedCodeInfo parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static GeneratedCodeInfo parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static GeneratedCodeInfo parseFrom(ByteString byteString) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static GeneratedCodeInfo parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static GeneratedCodeInfo parseFrom(byte[] bArr) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static GeneratedCodeInfo parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static GeneratedCodeInfo parseFrom(InputStream inputStream) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static GeneratedCodeInfo parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static GeneratedCodeInfo parseFrom(CodedInputStream codedInputStream) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static GeneratedCodeInfo parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (GeneratedCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class SourceCodeInfo extends GeneratedMessageLite<SourceCodeInfo, Builder> implements SourceCodeInfoOrBuilder {
        private static final SourceCodeInfo DEFAULT_INSTANCE;
        public static final int LOCATION_FIELD_NUMBER = 1;
        private static volatile Parser<SourceCodeInfo> PARSER;
        private Internal.ProtobufList<Location> location_ = GeneratedMessageLite.emptyProtobufList();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface LocationOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            SourceCodeInfo sourceCodeInfo = new SourceCodeInfo();
            DEFAULT_INSTANCE = sourceCodeInfo;
            GeneratedMessageLite.registerDefaultInstance(SourceCodeInfo.class, sourceCodeInfo);
        }

        private SourceCodeInfo() {
        }

        public static SourceCodeInfo getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static SourceCodeInfo parseDelimitedFrom(InputStream inputStream) {
            return (SourceCodeInfo) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static SourceCodeInfo parseFrom(ByteBuffer byteBuffer) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<SourceCodeInfo> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = z.a[methodToInvoke.ordinal()];
            int i2 = 0;
            switch (i) {
                case 1:
                    return new SourceCodeInfo();
                case 2:
                    return new Builder(i2);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0001\u0000\u0000\u0001\u0001\u0001\u0000\u0001\u0000\u0001\u001b", new Object[]{"location_", Location.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<SourceCodeInfo> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (SourceCodeInfo.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return (byte) 1;
                default:
                    kq0.g();
                case 7:
                    return null;
            }
        }

        public Location getLocation(int i) {
            return this.location_.get(i);
        }

        public int getLocationCount() {
            return this.location_.size();
        }

        public List<Location> getLocationList() {
            return this.location_;
        }

        public LocationOrBuilder getLocationOrBuilder(int i) {
            return this.location_.get(i);
        }

        public List<? extends LocationOrBuilder> getLocationOrBuilderList() {
            return this.location_;
        }

        public final void l(Iterable iterable) {
            p();
            AbstractMessageLite.addAll(iterable, this.location_);
        }

        public final void m(int i, Location location) {
            location.getClass();
            p();
            this.location_.add(i, location);
        }

        public final void n(Location location) {
            location.getClass();
            p();
            this.location_.add(location);
        }

        public final void o() {
            this.location_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void p() {
            Internal.ProtobufList<Location> protobufList = this.location_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.location_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void q(int i) {
            p();
            this.location_.remove(i);
        }

        public final void r(int i, Location location) {
            location.getClass();
            p();
            this.location_.set(i, location);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Location extends GeneratedMessageLite<Location, Builder> implements LocationOrBuilder {
            private static final Location DEFAULT_INSTANCE;
            public static final int LEADING_COMMENTS_FIELD_NUMBER = 3;
            public static final int LEADING_DETACHED_COMMENTS_FIELD_NUMBER = 6;
            private static volatile Parser<Location> PARSER = null;
            public static final int PATH_FIELD_NUMBER = 1;
            public static final int SPAN_FIELD_NUMBER = 2;
            public static final int TRAILING_COMMENTS_FIELD_NUMBER = 4;
            private int bitField0_;
            private int pathMemoizedSerializedSize = -1;
            private int spanMemoizedSerializedSize = -1;
            private Internal.IntList path_ = GeneratedMessageLite.emptyIntList();
            private Internal.IntList span_ = GeneratedMessageLite.emptyIntList();
            private String leadingComments_ = "";
            private String trailingComments_ = "";
            private Internal.ProtobufList<String> leadingDetachedComments_ = GeneratedMessageLite.emptyProtobufList();

            static {
                Location location = new Location();
                DEFAULT_INSTANCE = location;
                GeneratedMessageLite.registerDefaultInstance(Location.class, location);
            }

            private Location() {
            }

            public static Location getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static Location parseDelimitedFrom(InputStream inputStream) {
                return (Location) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Location parseFrom(ByteBuffer byteBuffer) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<Location> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            public final void A(int i, String str) {
                str.getClass();
                x();
                this.leadingDetachedComments_.set(i, str);
            }

            public final void B(int i, int i2) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.path_.b(i, i2);
            }

            public final void C(int i, int i2) {
                Internal.IntList intList = this.span_;
                if (!intList.isModifiable()) {
                    this.span_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.span_.b(i, i2);
            }

            public final void D(String str) {
                str.getClass();
                this.bitField0_ |= 2;
                this.trailingComments_ = str;
            }

            public final void E(ByteString byteString) {
                this.trailingComments_ = byteString.toStringUtf8();
                this.bitField0_ |= 2;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = z.a[methodToInvoke.ordinal()];
                int i2 = 0;
                switch (i) {
                    case 1:
                        return new Location();
                    case 2:
                        return new Builder(i2);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0001\u0006\u0005\u0000\u0003\u0000\u0001'\u0002'\u0003ဈ\u0000\u0004ဈ\u0001\u0006\u001a", new Object[]{"bitField0_", "path_", "span_", "leadingComments_", "trailingComments_", "leadingDetachedComments_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<Location> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (Location.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return (byte) 1;
                    default:
                        kq0.g();
                    case 7:
                        return null;
                }
            }

            public String getLeadingComments() {
                return this.leadingComments_;
            }

            public ByteString getLeadingCommentsBytes() {
                return ByteString.copyFromUtf8(this.leadingComments_);
            }

            public String getLeadingDetachedComments(int i) {
                return this.leadingDetachedComments_.get(i);
            }

            public ByteString getLeadingDetachedCommentsBytes(int i) {
                return ByteString.copyFromUtf8(this.leadingDetachedComments_.get(i));
            }

            public int getLeadingDetachedCommentsCount() {
                return this.leadingDetachedComments_.size();
            }

            public List<String> getLeadingDetachedCommentsList() {
                return this.leadingDetachedComments_;
            }

            public int getPath(int i) {
                return this.path_.getInt(i);
            }

            public int getPathCount() {
                return this.path_.size();
            }

            public List<Integer> getPathList() {
                return this.path_;
            }

            public int getSpan(int i) {
                return this.span_.getInt(i);
            }

            public int getSpanCount() {
                return this.span_.size();
            }

            public List<Integer> getSpanList() {
                return this.span_;
            }

            public String getTrailingComments() {
                return this.trailingComments_;
            }

            public ByteString getTrailingCommentsBytes() {
                return ByteString.copyFromUtf8(this.trailingComments_);
            }

            public boolean hasLeadingComments() {
                return (this.bitField0_ & 1) != 0;
            }

            public boolean hasTrailingComments() {
                return (this.bitField0_ & 2) != 0;
            }

            public final void l(Iterable iterable) {
                x();
                AbstractMessageLite.addAll(iterable, this.leadingDetachedComments_);
            }

            public final void m(Iterable iterable) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                AbstractMessageLite.addAll(iterable, this.path_);
            }

            public final void n(Iterable iterable) {
                Internal.IntList intList = this.span_;
                if (!intList.isModifiable()) {
                    this.span_ = GeneratedMessageLite.mutableCopy(intList);
                }
                AbstractMessageLite.addAll(iterable, this.span_);
            }

            public final void o(String str) {
                str.getClass();
                x();
                this.leadingDetachedComments_.add(str);
            }

            public final void p(ByteString byteString) {
                x();
                this.leadingDetachedComments_.add(byteString.toStringUtf8());
            }

            public final void q(int i) {
                Internal.IntList intList = this.path_;
                if (!intList.isModifiable()) {
                    this.path_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.path_.c(i);
            }

            public final void r(int i) {
                Internal.IntList intList = this.span_;
                if (!intList.isModifiable()) {
                    this.span_ = GeneratedMessageLite.mutableCopy(intList);
                }
                this.span_.c(i);
            }

            public final void s() {
                this.bitField0_ &= -2;
                this.leadingComments_ = getDefaultInstance().getLeadingComments();
            }

            public final void t() {
                this.leadingDetachedComments_ = GeneratedMessageLite.emptyProtobufList();
            }

            public final void u() {
                this.path_ = GeneratedMessageLite.emptyIntList();
            }

            public final void v() {
                this.span_ = GeneratedMessageLite.emptyIntList();
            }

            public final void w() {
                this.bitField0_ &= -3;
                this.trailingComments_ = getDefaultInstance().getTrailingComments();
            }

            public final void x() {
                Internal.ProtobufList<String> protobufList = this.leadingDetachedComments_;
                if (protobufList.isModifiable()) {
                    return;
                }
                this.leadingDetachedComments_ = GeneratedMessageLite.mutableCopy(protobufList);
            }

            public final void y(String str) {
                str.getClass();
                this.bitField0_ |= 1;
                this.leadingComments_ = str;
            }

            public final void z(ByteString byteString) {
                this.leadingComments_ = byteString.toStringUtf8();
                this.bitField0_ |= 1;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<Location, Builder> implements LocationOrBuilder {
                private Builder() {
                    super(Location.DEFAULT_INSTANCE);
                }

                public Builder addAllLeadingDetachedComments(Iterable<String> iterable) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.l(iterable);
                    return this;
                }

                public Builder addAllPath(Iterable<? extends Integer> iterable) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.m(iterable);
                    return this;
                }

                public Builder addAllSpan(Iterable<? extends Integer> iterable) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.n(iterable);
                    return this;
                }

                public Builder addLeadingDetachedComments(String str) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.o(str);
                    return this;
                }

                public Builder addLeadingDetachedCommentsBytes(ByteString byteString) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.p(byteString);
                    return this;
                }

                public Builder addPath(int i) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i2 = Location.PATH_FIELD_NUMBER;
                    location.q(i);
                    return this;
                }

                public Builder addSpan(int i) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i2 = Location.PATH_FIELD_NUMBER;
                    location.r(i);
                    return this;
                }

                public Builder clearLeadingComments() {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.s();
                    return this;
                }

                public Builder clearLeadingDetachedComments() {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.t();
                    return this;
                }

                public Builder clearPath() {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.u();
                    return this;
                }

                public Builder clearSpan() {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.v();
                    return this;
                }

                public Builder clearTrailingComments() {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.w();
                    return this;
                }

                public String getLeadingComments() {
                    return ((Location) this.instance).getLeadingComments();
                }

                public ByteString getLeadingCommentsBytes() {
                    return ((Location) this.instance).getLeadingCommentsBytes();
                }

                public String getLeadingDetachedComments(int i) {
                    return ((Location) this.instance).getLeadingDetachedComments(i);
                }

                public ByteString getLeadingDetachedCommentsBytes(int i) {
                    return ((Location) this.instance).getLeadingDetachedCommentsBytes(i);
                }

                public int getLeadingDetachedCommentsCount() {
                    return ((Location) this.instance).getLeadingDetachedCommentsCount();
                }

                public List<String> getLeadingDetachedCommentsList() {
                    return Collections.unmodifiableList(((Location) this.instance).getLeadingDetachedCommentsList());
                }

                public int getPath(int i) {
                    return ((Location) this.instance).getPath(i);
                }

                public int getPathCount() {
                    return ((Location) this.instance).getPathCount();
                }

                public List<Integer> getPathList() {
                    return Collections.unmodifiableList(((Location) this.instance).getPathList());
                }

                public int getSpan(int i) {
                    return ((Location) this.instance).getSpan(i);
                }

                public int getSpanCount() {
                    return ((Location) this.instance).getSpanCount();
                }

                public List<Integer> getSpanList() {
                    return Collections.unmodifiableList(((Location) this.instance).getSpanList());
                }

                public String getTrailingComments() {
                    return ((Location) this.instance).getTrailingComments();
                }

                public ByteString getTrailingCommentsBytes() {
                    return ((Location) this.instance).getTrailingCommentsBytes();
                }

                public boolean hasLeadingComments() {
                    return ((Location) this.instance).hasLeadingComments();
                }

                public boolean hasTrailingComments() {
                    return ((Location) this.instance).hasTrailingComments();
                }

                public Builder setLeadingComments(String str) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.y(str);
                    return this;
                }

                public Builder setLeadingCommentsBytes(ByteString byteString) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.z(byteString);
                    return this;
                }

                public Builder setLeadingDetachedComments(int i, String str) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i2 = Location.PATH_FIELD_NUMBER;
                    location.A(i, str);
                    return this;
                }

                public Builder setPath(int i, int i2) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i3 = Location.PATH_FIELD_NUMBER;
                    location.B(i, i2);
                    return this;
                }

                public Builder setSpan(int i, int i2) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i3 = Location.PATH_FIELD_NUMBER;
                    location.C(i, i2);
                    return this;
                }

                public Builder setTrailingComments(String str) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.D(str);
                    return this;
                }

                public Builder setTrailingCommentsBytes(ByteString byteString) {
                    copyOnWrite();
                    Location location = (Location) this.instance;
                    int i = Location.PATH_FIELD_NUMBER;
                    location.E(byteString);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(Location location) {
                return DEFAULT_INSTANCE.createBuilder(location);
            }

            public static Location parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Location parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static Location parseFrom(ByteString byteString) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static Location parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static Location parseFrom(byte[] bArr) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static Location parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static Location parseFrom(InputStream inputStream) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static Location parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static Location parseFrom(CodedInputStream codedInputStream) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static Location parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (Location) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<SourceCodeInfo, Builder> implements SourceCodeInfoOrBuilder {
            private Builder() {
                super(SourceCodeInfo.DEFAULT_INSTANCE);
            }

            public Builder addAllLocation(Iterable<? extends Location> iterable) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.l(iterable);
                return this;
            }

            public Builder addLocation(Location.Builder builder) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                Location locationBuild = builder.build();
                int i = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.n(locationBuild);
                return this;
            }

            public Builder clearLocation() {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.o();
                return this;
            }

            public Location getLocation(int i) {
                return ((SourceCodeInfo) this.instance).getLocation(i);
            }

            public int getLocationCount() {
                return ((SourceCodeInfo) this.instance).getLocationCount();
            }

            public List<Location> getLocationList() {
                return Collections.unmodifiableList(((SourceCodeInfo) this.instance).getLocationList());
            }

            public Builder removeLocation(int i) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i2 = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.q(i);
                return this;
            }

            public Builder setLocation(int i, Location.Builder builder) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                Location locationBuild = builder.build();
                int i2 = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.r(i, locationBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addLocation(int i, Location location) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i2 = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.m(i, location);
                return this;
            }

            public Builder setLocation(int i, Location location) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i2 = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.r(i, location);
                return this;
            }

            public Builder addLocation(Location location) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                int i = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.n(location);
                return this;
            }

            public Builder addLocation(int i, Location.Builder builder) {
                copyOnWrite();
                SourceCodeInfo sourceCodeInfo = (SourceCodeInfo) this.instance;
                Location locationBuild = builder.build();
                int i2 = SourceCodeInfo.LOCATION_FIELD_NUMBER;
                sourceCodeInfo.m(i, locationBuild);
                return this;
            }
        }

        public static Builder newBuilder(SourceCodeInfo sourceCodeInfo) {
            return DEFAULT_INSTANCE.createBuilder(sourceCodeInfo);
        }

        public static SourceCodeInfo parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static SourceCodeInfo parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static SourceCodeInfo parseFrom(ByteString byteString) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static SourceCodeInfo parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static SourceCodeInfo parseFrom(byte[] bArr) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static SourceCodeInfo parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static SourceCodeInfo parseFrom(InputStream inputStream) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static SourceCodeInfo parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static SourceCodeInfo parseFrom(CodedInputStream codedInputStream) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static SourceCodeInfo parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (SourceCodeInfo) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class UninterpretedOption extends GeneratedMessageLite<UninterpretedOption, Builder> implements UninterpretedOptionOrBuilder {
        public static final int AGGREGATE_VALUE_FIELD_NUMBER = 8;
        private static final UninterpretedOption DEFAULT_INSTANCE;
        public static final int DOUBLE_VALUE_FIELD_NUMBER = 6;
        public static final int IDENTIFIER_VALUE_FIELD_NUMBER = 3;
        public static final int NAME_FIELD_NUMBER = 2;
        public static final int NEGATIVE_INT_VALUE_FIELD_NUMBER = 5;
        private static volatile Parser<UninterpretedOption> PARSER = null;
        public static final int POSITIVE_INT_VALUE_FIELD_NUMBER = 4;
        public static final int STRING_VALUE_FIELD_NUMBER = 7;
        private int bitField0_;
        private double doubleValue_;
        private long negativeIntValue_;
        private long positiveIntValue_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<NamePart> name_ = GeneratedMessageLite.emptyProtobufList();
        private String identifierValue_ = "";
        private ByteString stringValue_ = ByteString.EMPTY;
        private String aggregateValue_ = "";

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface NamePartOrBuilder extends MessageLiteOrBuilder {
        }

        static {
            UninterpretedOption uninterpretedOption = new UninterpretedOption();
            DEFAULT_INSTANCE = uninterpretedOption;
            GeneratedMessageLite.registerDefaultInstance(UninterpretedOption.class, uninterpretedOption);
        }

        private UninterpretedOption() {
        }

        public static UninterpretedOption getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static UninterpretedOption parseDelimitedFrom(InputStream inputStream) {
            return (UninterpretedOption) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static UninterpretedOption parseFrom(ByteBuffer byteBuffer) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<UninterpretedOption> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.identifierValue_ = str;
        }

        public final void B(ByteString byteString) {
            this.identifierValue_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void C(int i, NamePart namePart) {
            namePart.getClass();
            v();
            this.name_.set(i, namePart);
        }

        public final void D(long j) {
            this.bitField0_ |= 4;
            this.negativeIntValue_ = j;
        }

        public final void E(long j) {
            this.bitField0_ |= 2;
            this.positiveIntValue_ = j;
        }

        public final void F(ByteString byteString) {
            byteString.getClass();
            this.bitField0_ |= 16;
            this.stringValue_ = byteString;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new UninterpretedOption();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0007\u0000\u0001\u0002\b\u0007\u0000\u0001\u0001\u0002Л\u0003ဈ\u0000\u0004ဃ\u0001\u0005ဂ\u0002\u0006က\u0003\u0007ည\u0004\bဈ\u0005", new Object[]{"bitField0_", "name_", NamePart.class, "identifierValue_", "positiveIntValue_", "negativeIntValue_", "doubleValue_", "stringValue_", "aggregateValue_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<UninterpretedOption> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (UninterpretedOption.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public String getAggregateValue() {
            return this.aggregateValue_;
        }

        public ByteString getAggregateValueBytes() {
            return ByteString.copyFromUtf8(this.aggregateValue_);
        }

        public double getDoubleValue() {
            return this.doubleValue_;
        }

        public String getIdentifierValue() {
            return this.identifierValue_;
        }

        public ByteString getIdentifierValueBytes() {
            return ByteString.copyFromUtf8(this.identifierValue_);
        }

        public NamePart getName(int i) {
            return this.name_.get(i);
        }

        public int getNameCount() {
            return this.name_.size();
        }

        public List<NamePart> getNameList() {
            return this.name_;
        }

        public NamePartOrBuilder getNameOrBuilder(int i) {
            return this.name_.get(i);
        }

        public List<? extends NamePartOrBuilder> getNameOrBuilderList() {
            return this.name_;
        }

        public long getNegativeIntValue() {
            return this.negativeIntValue_;
        }

        public long getPositiveIntValue() {
            return this.positiveIntValue_;
        }

        public ByteString getStringValue() {
            return this.stringValue_;
        }

        public boolean hasAggregateValue() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasDoubleValue() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasIdentifierValue() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasNegativeIntValue() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasPositiveIntValue() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasStringValue() {
            return (this.bitField0_ & 16) != 0;
        }

        public final void l(Iterable iterable) {
            v();
            AbstractMessageLite.addAll(iterable, this.name_);
        }

        public final void m(int i, NamePart namePart) {
            namePart.getClass();
            v();
            this.name_.add(i, namePart);
        }

        public final void n(NamePart namePart) {
            namePart.getClass();
            v();
            this.name_.add(namePart);
        }

        public final void o() {
            this.bitField0_ &= -33;
            this.aggregateValue_ = getDefaultInstance().getAggregateValue();
        }

        public final void p() {
            this.bitField0_ &= -9;
            this.doubleValue_ = 0.0d;
        }

        public final void q() {
            this.bitField0_ &= -2;
            this.identifierValue_ = getDefaultInstance().getIdentifierValue();
        }

        public final void r() {
            this.name_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void s() {
            this.bitField0_ &= -5;
            this.negativeIntValue_ = 0L;
        }

        public final void t() {
            this.bitField0_ &= -3;
            this.positiveIntValue_ = 0L;
        }

        public final void u() {
            this.bitField0_ &= -17;
            this.stringValue_ = getDefaultInstance().getStringValue();
        }

        public final void v() {
            Internal.ProtobufList<NamePart> protobufList = this.name_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.name_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void w(int i) {
            v();
            this.name_.remove(i);
        }

        public final void x(String str) {
            str.getClass();
            this.bitField0_ |= 32;
            this.aggregateValue_ = str;
        }

        public final void y(ByteString byteString) {
            this.aggregateValue_ = byteString.toStringUtf8();
            this.bitField0_ |= 32;
        }

        public final void z(double d) {
            this.bitField0_ |= 8;
            this.doubleValue_ = d;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class NamePart extends GeneratedMessageLite<NamePart, Builder> implements NamePartOrBuilder {
            private static final NamePart DEFAULT_INSTANCE;
            public static final int IS_EXTENSION_FIELD_NUMBER = 2;
            public static final int NAME_PART_FIELD_NUMBER = 1;
            private static volatile Parser<NamePart> PARSER;
            private int bitField0_;
            private boolean isExtension_;
            private byte memoizedIsInitialized = 2;
            private String namePart_ = "";

            static {
                NamePart namePart = new NamePart();
                DEFAULT_INSTANCE = namePart;
                GeneratedMessageLite.registerDefaultInstance(NamePart.class, namePart);
            }

            private NamePart() {
            }

            public static NamePart getDefaultInstance() {
                return DEFAULT_INSTANCE;
            }

            public static Builder newBuilder() {
                return DEFAULT_INSTANCE.createBuilder();
            }

            public static NamePart parseDelimitedFrom(InputStream inputStream) {
                return (NamePart) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static NamePart parseFrom(ByteBuffer byteBuffer) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
            }

            public static Parser<NamePart> parser() {
                return DEFAULT_INSTANCE.getParserForType();
            }

            @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
            public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
                Parser defaultInstanceBasedParser;
                int i = 0;
                switch (z.a[methodToInvoke.ordinal()]) {
                    case 1:
                        return new NamePart();
                    case 2:
                        return new Builder(i);
                    case 3:
                        return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0002\u0001ᔈ\u0000\u0002ᔇ\u0001", new Object[]{"bitField0_", "namePart_", "isExtension_"});
                    case 4:
                        return DEFAULT_INSTANCE;
                    case 5:
                        Parser<NamePart> parser = PARSER;
                        if (parser != null) {
                            return parser;
                        }
                        synchronized (NamePart.class) {
                            try {
                                defaultInstanceBasedParser = PARSER;
                                if (defaultInstanceBasedParser == null) {
                                    defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                    PARSER = defaultInstanceBasedParser;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                            break;
                        }
                        return defaultInstanceBasedParser;
                    case 6:
                        return Byte.valueOf(this.memoizedIsInitialized);
                    case 7:
                        this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                        return null;
                    default:
                        kq0.g();
                        return null;
                }
            }

            public boolean getIsExtension() {
                return this.isExtension_;
            }

            public String getNamePart() {
                return this.namePart_;
            }

            public ByteString getNamePartBytes() {
                return ByteString.copyFromUtf8(this.namePart_);
            }

            public boolean hasIsExtension() {
                return (this.bitField0_ & 2) != 0;
            }

            public boolean hasNamePart() {
                return (this.bitField0_ & 1) != 0;
            }

            public final void l() {
                this.bitField0_ &= -3;
                this.isExtension_ = false;
            }

            public final void m() {
                this.bitField0_ &= -2;
                this.namePart_ = getDefaultInstance().getNamePart();
            }

            public final void n(boolean z) {
                this.bitField0_ |= 2;
                this.isExtension_ = z;
            }

            public final void o(String str) {
                str.getClass();
                this.bitField0_ |= 1;
                this.namePart_ = str;
            }

            public final void p(ByteString byteString) {
                this.namePart_ = byteString.toStringUtf8();
                this.bitField0_ |= 1;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static final class Builder extends GeneratedMessageLite.Builder<NamePart, Builder> implements NamePartOrBuilder {
                private Builder() {
                    super(NamePart.DEFAULT_INSTANCE);
                }

                public Builder clearIsExtension() {
                    copyOnWrite();
                    NamePart namePart = (NamePart) this.instance;
                    int i = NamePart.NAME_PART_FIELD_NUMBER;
                    namePart.l();
                    return this;
                }

                public Builder clearNamePart() {
                    copyOnWrite();
                    NamePart namePart = (NamePart) this.instance;
                    int i = NamePart.NAME_PART_FIELD_NUMBER;
                    namePart.m();
                    return this;
                }

                public boolean getIsExtension() {
                    return ((NamePart) this.instance).getIsExtension();
                }

                public String getNamePart() {
                    return ((NamePart) this.instance).getNamePart();
                }

                public ByteString getNamePartBytes() {
                    return ((NamePart) this.instance).getNamePartBytes();
                }

                public boolean hasIsExtension() {
                    return ((NamePart) this.instance).hasIsExtension();
                }

                public boolean hasNamePart() {
                    return ((NamePart) this.instance).hasNamePart();
                }

                public Builder setIsExtension(boolean z) {
                    copyOnWrite();
                    NamePart namePart = (NamePart) this.instance;
                    int i = NamePart.NAME_PART_FIELD_NUMBER;
                    namePart.n(z);
                    return this;
                }

                public Builder setNamePart(String str) {
                    copyOnWrite();
                    NamePart namePart = (NamePart) this.instance;
                    int i = NamePart.NAME_PART_FIELD_NUMBER;
                    namePart.o(str);
                    return this;
                }

                public Builder setNamePartBytes(ByteString byteString) {
                    copyOnWrite();
                    NamePart namePart = (NamePart) this.instance;
                    int i = NamePart.NAME_PART_FIELD_NUMBER;
                    namePart.p(byteString);
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }

            public static Builder newBuilder(NamePart namePart) {
                return DEFAULT_INSTANCE.createBuilder(namePart);
            }

            public static NamePart parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static NamePart parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
            }

            public static NamePart parseFrom(ByteString byteString) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
            }

            public static NamePart parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
            }

            public static NamePart parseFrom(byte[] bArr) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
            }

            public static NamePart parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
            }

            public static NamePart parseFrom(InputStream inputStream) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
            }

            public static NamePart parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
            }

            public static NamePart parseFrom(CodedInputStream codedInputStream) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
            }

            public static NamePart parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
                return (NamePart) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<UninterpretedOption, Builder> implements UninterpretedOptionOrBuilder {
            private Builder() {
                super(UninterpretedOption.DEFAULT_INSTANCE);
            }

            public Builder addAllName(Iterable<? extends NamePart> iterable) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.l(iterable);
                return this;
            }

            public Builder addName(NamePart.Builder builder) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                NamePart namePartBuild = builder.build();
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.n(namePartBuild);
                return this;
            }

            public Builder clearAggregateValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.o();
                return this;
            }

            public Builder clearDoubleValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.p();
                return this;
            }

            public Builder clearIdentifierValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.q();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.r();
                return this;
            }

            public Builder clearNegativeIntValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.s();
                return this;
            }

            public Builder clearPositiveIntValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.t();
                return this;
            }

            public Builder clearStringValue() {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.u();
                return this;
            }

            public String getAggregateValue() {
                return ((UninterpretedOption) this.instance).getAggregateValue();
            }

            public ByteString getAggregateValueBytes() {
                return ((UninterpretedOption) this.instance).getAggregateValueBytes();
            }

            public double getDoubleValue() {
                return ((UninterpretedOption) this.instance).getDoubleValue();
            }

            public String getIdentifierValue() {
                return ((UninterpretedOption) this.instance).getIdentifierValue();
            }

            public ByteString getIdentifierValueBytes() {
                return ((UninterpretedOption) this.instance).getIdentifierValueBytes();
            }

            public NamePart getName(int i) {
                return ((UninterpretedOption) this.instance).getName(i);
            }

            public int getNameCount() {
                return ((UninterpretedOption) this.instance).getNameCount();
            }

            public List<NamePart> getNameList() {
                return Collections.unmodifiableList(((UninterpretedOption) this.instance).getNameList());
            }

            public long getNegativeIntValue() {
                return ((UninterpretedOption) this.instance).getNegativeIntValue();
            }

            public long getPositiveIntValue() {
                return ((UninterpretedOption) this.instance).getPositiveIntValue();
            }

            public ByteString getStringValue() {
                return ((UninterpretedOption) this.instance).getStringValue();
            }

            public boolean hasAggregateValue() {
                return ((UninterpretedOption) this.instance).hasAggregateValue();
            }

            public boolean hasDoubleValue() {
                return ((UninterpretedOption) this.instance).hasDoubleValue();
            }

            public boolean hasIdentifierValue() {
                return ((UninterpretedOption) this.instance).hasIdentifierValue();
            }

            public boolean hasNegativeIntValue() {
                return ((UninterpretedOption) this.instance).hasNegativeIntValue();
            }

            public boolean hasPositiveIntValue() {
                return ((UninterpretedOption) this.instance).hasPositiveIntValue();
            }

            public boolean hasStringValue() {
                return ((UninterpretedOption) this.instance).hasStringValue();
            }

            public Builder removeName(int i) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i2 = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.w(i);
                return this;
            }

            public Builder setAggregateValue(String str) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.x(str);
                return this;
            }

            public Builder setAggregateValueBytes(ByteString byteString) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.y(byteString);
                return this;
            }

            public Builder setDoubleValue(double d) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.z(d);
                return this;
            }

            public Builder setIdentifierValue(String str) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.A(str);
                return this;
            }

            public Builder setIdentifierValueBytes(ByteString byteString) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.B(byteString);
                return this;
            }

            public Builder setName(int i, NamePart.Builder builder) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                NamePart namePartBuild = builder.build();
                int i2 = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.C(i, namePartBuild);
                return this;
            }

            public Builder setNegativeIntValue(long j) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.D(j);
                return this;
            }

            public Builder setPositiveIntValue(long j) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.E(j);
                return this;
            }

            public Builder setStringValue(ByteString byteString) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.F(byteString);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addName(int i, NamePart namePart) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i2 = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.m(i, namePart);
                return this;
            }

            public Builder setName(int i, NamePart namePart) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i2 = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.C(i, namePart);
                return this;
            }

            public Builder addName(NamePart namePart) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                int i = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.n(namePart);
                return this;
            }

            public Builder addName(int i, NamePart.Builder builder) {
                copyOnWrite();
                UninterpretedOption uninterpretedOption = (UninterpretedOption) this.instance;
                NamePart namePartBuild = builder.build();
                int i2 = UninterpretedOption.NAME_FIELD_NUMBER;
                uninterpretedOption.m(i, namePartBuild);
                return this;
            }
        }

        public static Builder newBuilder(UninterpretedOption uninterpretedOption) {
            return DEFAULT_INSTANCE.createBuilder(uninterpretedOption);
        }

        public static UninterpretedOption parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static UninterpretedOption parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static UninterpretedOption parseFrom(ByteString byteString) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static UninterpretedOption parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static UninterpretedOption parseFrom(byte[] bArr) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static UninterpretedOption parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static UninterpretedOption parseFrom(InputStream inputStream) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static UninterpretedOption parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static UninterpretedOption parseFrom(CodedInputStream codedInputStream) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static UninterpretedOption parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (UninterpretedOption) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class EnumOptions extends GeneratedMessageLite.ExtendableMessage<EnumOptions, Builder> implements EnumOptionsOrBuilder {
        public static final int ALLOW_ALIAS_FIELD_NUMBER = 2;
        private static final EnumOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 3;
        public static final int DEPRECATED_LEGACY_JSON_FIELD_CONFLICTS_FIELD_NUMBER = 6;
        public static final int FEATURES_FIELD_NUMBER = 7;
        private static volatile Parser<EnumOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private boolean allowAlias_;
        private int bitField0_;
        private boolean deprecatedLegacyJsonFieldConflicts_;
        private boolean deprecated_;
        private FeatureSet features_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            EnumOptions enumOptions = new EnumOptions();
            DEFAULT_INSTANCE = enumOptions;
            GeneratedMessageLite.registerDefaultInstance(EnumOptions.class, enumOptions);
        }

        private EnumOptions() {
        }

        public static EnumOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static EnumOptions parseDelimitedFrom(InputStream inputStream) {
            return (EnumOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumOptions parseFrom(ByteBuffer byteBuffer) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<EnumOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(boolean z) {
            this.bitField0_ |= 2;
            this.deprecated_ = z;
        }

        public final void B(boolean z) {
            this.bitField0_ |= 4;
            this.deprecatedLegacyJsonFieldConflicts_ = z;
        }

        public final void C(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 8;
        }

        public final void D(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new EnumOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0002ϧ\u0005\u0000\u0001\u0002\u0002ဇ\u0000\u0003ဇ\u0001\u0006ဇ\u0002\u0007ᐉ\u0003ϧЛ", new Object[]{"bitField0_", "allowAlias_", "deprecated_", "deprecatedLegacyJsonFieldConflicts_", "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<EnumOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (EnumOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getAllowAlias() {
            return this.allowAlias_;
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        @Deprecated
        public boolean getDeprecatedLegacyJsonFieldConflicts() {
            return this.deprecatedLegacyJsonFieldConflicts_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasAllowAlias() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 2) != 0;
        }

        @Deprecated
        public boolean hasDeprecatedLegacyJsonFieldConflicts() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 8) != 0;
        }

        public final void o(Iterable iterable) {
            w();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.bitField0_ &= -2;
            this.allowAlias_ = false;
        }

        public final void s() {
            this.bitField0_ &= -3;
            this.deprecated_ = false;
        }

        public final void t() {
            this.bitField0_ &= -5;
            this.deprecatedLegacyJsonFieldConflicts_ = false;
        }

        public final void u() {
            this.features_ = null;
            this.bitField0_ &= -9;
        }

        public final void v() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void w() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void x(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 8;
        }

        public final void y(int i) {
            w();
            this.uninterpretedOption_.remove(i);
        }

        public final void z(boolean z) {
            this.bitField0_ |= 1;
            this.allowAlias_ = z;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<EnumOptions, Builder> implements EnumOptionsOrBuilder {
            private Builder() {
                super(EnumOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearAllowAlias() {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.r();
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.s();
                return this;
            }

            @Deprecated
            public Builder clearDeprecatedLegacyJsonFieldConflicts() {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.t();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.u();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.v();
                return this;
            }

            public boolean getAllowAlias() {
                return ((EnumOptions) this.instance).getAllowAlias();
            }

            public boolean getDeprecated() {
                return ((EnumOptions) this.instance).getDeprecated();
            }

            @Deprecated
            public boolean getDeprecatedLegacyJsonFieldConflicts() {
                return ((EnumOptions) this.instance).getDeprecatedLegacyJsonFieldConflicts();
            }

            public FeatureSet getFeatures() {
                return ((EnumOptions) this.instance).getFeatures();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((EnumOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((EnumOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((EnumOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasAllowAlias() {
                return ((EnumOptions) this.instance).hasAllowAlias();
            }

            public boolean hasDeprecated() {
                return ((EnumOptions) this.instance).hasDeprecated();
            }

            @Deprecated
            public boolean hasDeprecatedLegacyJsonFieldConflicts() {
                return ((EnumOptions) this.instance).hasDeprecatedLegacyJsonFieldConflicts();
            }

            public boolean hasFeatures() {
                return ((EnumOptions) this.instance).hasFeatures();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.x(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i2 = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.y(i);
                return this;
            }

            public Builder setAllowAlias(boolean z) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.z(z);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.A(z);
                return this;
            }

            @Deprecated
            public Builder setDeprecatedLegacyJsonFieldConflicts(boolean z) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.B(z);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.C(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.D(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i2 = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.C(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i2 = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.D(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                int i = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumOptions enumOptions = (EnumOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = EnumOptions.ALLOW_ALIAS_FIELD_NUMBER;
                enumOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(EnumOptions enumOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(enumOptions);
        }

        public static EnumOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static EnumOptions parseFrom(ByteString byteString) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static EnumOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static EnumOptions parseFrom(byte[] bArr) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static EnumOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static EnumOptions parseFrom(InputStream inputStream) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumOptions parseFrom(CodedInputStream codedInputStream) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static EnumOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class EnumValueDescriptorProto extends GeneratedMessageLite<EnumValueDescriptorProto, Builder> implements EnumValueDescriptorProtoOrBuilder {
        private static final EnumValueDescriptorProto DEFAULT_INSTANCE;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int NUMBER_FIELD_NUMBER = 2;
        public static final int OPTIONS_FIELD_NUMBER = 3;
        private static volatile Parser<EnumValueDescriptorProto> PARSER;
        private int bitField0_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private int number_;
        private EnumValueOptions options_;

        static {
            EnumValueDescriptorProto enumValueDescriptorProto = new EnumValueDescriptorProto();
            DEFAULT_INSTANCE = enumValueDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(EnumValueDescriptorProto.class, enumValueDescriptorProto);
        }

        private EnumValueDescriptorProto() {
        }

        public static EnumValueDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static EnumValueDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumValueDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<EnumValueDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new EnumValueDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0001\u0001ဈ\u0000\u0002င\u0001\u0003ᐉ\u0002", new Object[]{"bitField0_", "name_", "number_", "options_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<EnumValueDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (EnumValueDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public int getNumber() {
            return this.number_;
        }

        public EnumValueOptions getOptions() {
            EnumValueOptions enumValueOptions = this.options_;
            return enumValueOptions == null ? EnumValueOptions.getDefaultInstance() : enumValueOptions;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasNumber() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 4) != 0;
        }

        public final void l() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void m() {
            this.bitField0_ &= -3;
            this.number_ = 0;
        }

        public final void n() {
            this.options_ = null;
            this.bitField0_ &= -5;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void o(EnumValueOptions enumValueOptions) {
            enumValueOptions.getClass();
            EnumValueOptions enumValueOptions2 = this.options_;
            if (enumValueOptions2 == null || enumValueOptions2 == EnumValueOptions.getDefaultInstance()) {
                this.options_ = enumValueOptions;
            } else {
                this.options_ = ((EnumValueOptions.Builder) EnumValueOptions.newBuilder(this.options_).mergeFrom(enumValueOptions)).buildPartial();
            }
            this.bitField0_ |= 4;
        }

        public final void p(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void q(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void r(int i) {
            this.bitField0_ |= 2;
            this.number_ = i;
        }

        public final void s(EnumValueOptions enumValueOptions) {
            enumValueOptions.getClass();
            this.options_ = enumValueOptions;
            this.bitField0_ |= 4;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<EnumValueDescriptorProto, Builder> implements EnumValueDescriptorProtoOrBuilder {
            private Builder() {
                super(EnumValueDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder clearName() {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.l();
                return this;
            }

            public Builder clearNumber() {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.m();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.n();
                return this;
            }

            public String getName() {
                return ((EnumValueDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((EnumValueDescriptorProto) this.instance).getNameBytes();
            }

            public int getNumber() {
                return ((EnumValueDescriptorProto) this.instance).getNumber();
            }

            public EnumValueOptions getOptions() {
                return ((EnumValueDescriptorProto) this.instance).getOptions();
            }

            public boolean hasName() {
                return ((EnumValueDescriptorProto) this.instance).hasName();
            }

            public boolean hasNumber() {
                return ((EnumValueDescriptorProto) this.instance).hasNumber();
            }

            public boolean hasOptions() {
                return ((EnumValueDescriptorProto) this.instance).hasOptions();
            }

            public Builder mergeOptions(EnumValueOptions enumValueOptions) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.o(enumValueOptions);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.p(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.q(byteString);
                return this;
            }

            public Builder setNumber(int i) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i2 = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.r(i);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(EnumValueOptions.Builder builder) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                EnumValueOptions enumValueOptions = (EnumValueOptions) builder.build();
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.s(enumValueOptions);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder setOptions(EnumValueOptions enumValueOptions) {
                copyOnWrite();
                EnumValueDescriptorProto enumValueDescriptorProto = (EnumValueDescriptorProto) this.instance;
                int i = EnumValueDescriptorProto.NAME_FIELD_NUMBER;
                enumValueDescriptorProto.s(enumValueOptions);
                return this;
            }
        }

        public static Builder newBuilder(EnumValueDescriptorProto enumValueDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(enumValueDescriptorProto);
        }

        public static EnumValueDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumValueDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static EnumValueDescriptorProto parseFrom(ByteString byteString) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static EnumValueDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static EnumValueDescriptorProto parseFrom(byte[] bArr) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static EnumValueDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static EnumValueDescriptorProto parseFrom(InputStream inputStream) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumValueDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumValueDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static EnumValueDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class EnumValueOptions extends GeneratedMessageLite.ExtendableMessage<EnumValueOptions, Builder> implements EnumValueOptionsOrBuilder {
        public static final int DEBUG_REDACT_FIELD_NUMBER = 3;
        private static final EnumValueOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 1;
        public static final int FEATURES_FIELD_NUMBER = 2;
        public static final int FEATURE_SUPPORT_FIELD_NUMBER = 4;
        private static volatile Parser<EnumValueOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private boolean debugRedact_;
        private boolean deprecated_;
        private FieldOptions.FeatureSupport featureSupport_;
        private FeatureSet features_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            EnumValueOptions enumValueOptions = new EnumValueOptions();
            DEFAULT_INSTANCE = enumValueOptions;
            GeneratedMessageLite.registerDefaultInstance(EnumValueOptions.class, enumValueOptions);
        }

        private EnumValueOptions() {
        }

        public static EnumValueOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static EnumValueOptions parseDelimitedFrom(InputStream inputStream) {
            return (EnumValueOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumValueOptions parseFrom(ByteBuffer byteBuffer) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<EnumValueOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(boolean z) {
            this.bitField0_ |= 4;
            this.debugRedact_ = z;
        }

        public final void B(boolean z) {
            this.bitField0_ |= 1;
            this.deprecated_ = z;
        }

        public final void C(FieldOptions.FeatureSupport featureSupport) {
            featureSupport.getClass();
            this.featureSupport_ = featureSupport;
            this.bitField0_ |= 8;
        }

        public final void D(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 2;
        }

        public final void E(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new EnumValueOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0005\u0000\u0001\u0001ϧ\u0005\u0000\u0001\u0002\u0001ဇ\u0000\u0002ᐉ\u0001\u0003ဇ\u0002\u0004ဉ\u0003ϧЛ", new Object[]{"bitField0_", "deprecated_", "features_", "debugRedact_", "featureSupport_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<EnumValueOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (EnumValueOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getDebugRedact() {
            return this.debugRedact_;
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        public FieldOptions.FeatureSupport getFeatureSupport() {
            FieldOptions.FeatureSupport featureSupport = this.featureSupport_;
            return featureSupport == null ? FieldOptions.FeatureSupport.getDefaultInstance() : featureSupport;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasDebugRedact() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasFeatureSupport() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void o(Iterable iterable) {
            w();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            w();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.bitField0_ &= -5;
            this.debugRedact_ = false;
        }

        public final void s() {
            this.bitField0_ &= -2;
            this.deprecated_ = false;
        }

        public final void t() {
            this.featureSupport_ = null;
            this.bitField0_ &= -9;
        }

        public final void u() {
            this.features_ = null;
            this.bitField0_ &= -3;
        }

        public final void v() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void w() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void x(FieldOptions.FeatureSupport featureSupport) {
            featureSupport.getClass();
            FieldOptions.FeatureSupport featureSupport2 = this.featureSupport_;
            if (featureSupport2 == null || featureSupport2 == FieldOptions.FeatureSupport.getDefaultInstance()) {
                this.featureSupport_ = featureSupport;
            } else {
                this.featureSupport_ = FieldOptions.FeatureSupport.newBuilder(this.featureSupport_).mergeFrom(featureSupport).buildPartial();
            }
            this.bitField0_ |= 8;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void y(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 2;
        }

        public final void z(int i) {
            w();
            this.uninterpretedOption_.remove(i);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<EnumValueOptions, Builder> implements EnumValueOptionsOrBuilder {
            private Builder() {
                super(EnumValueOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearDebugRedact() {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.r();
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.s();
                return this;
            }

            public Builder clearFeatureSupport() {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.t();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.u();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.v();
                return this;
            }

            public boolean getDebugRedact() {
                return ((EnumValueOptions) this.instance).getDebugRedact();
            }

            public boolean getDeprecated() {
                return ((EnumValueOptions) this.instance).getDeprecated();
            }

            public FieldOptions.FeatureSupport getFeatureSupport() {
                return ((EnumValueOptions) this.instance).getFeatureSupport();
            }

            public FeatureSet getFeatures() {
                return ((EnumValueOptions) this.instance).getFeatures();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((EnumValueOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((EnumValueOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((EnumValueOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasDebugRedact() {
                return ((EnumValueOptions) this.instance).hasDebugRedact();
            }

            public boolean hasDeprecated() {
                return ((EnumValueOptions) this.instance).hasDeprecated();
            }

            public boolean hasFeatureSupport() {
                return ((EnumValueOptions) this.instance).hasFeatureSupport();
            }

            public boolean hasFeatures() {
                return ((EnumValueOptions) this.instance).hasFeatures();
            }

            public Builder mergeFeatureSupport(FieldOptions.FeatureSupport featureSupport) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.x(featureSupport);
                return this;
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.y(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i2 = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.z(i);
                return this;
            }

            public Builder setDebugRedact(boolean z) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.A(z);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.B(z);
                return this;
            }

            public Builder setFeatureSupport(FieldOptions.FeatureSupport.Builder builder) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                FieldOptions.FeatureSupport featureSupportBuild = builder.build();
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.C(featureSupportBuild);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.D(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.E(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i2 = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatureSupport(FieldOptions.FeatureSupport featureSupport) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.C(featureSupport);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.D(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i2 = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.E(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                int i = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                EnumValueOptions enumValueOptions = (EnumValueOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = EnumValueOptions.DEPRECATED_FIELD_NUMBER;
                enumValueOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(EnumValueOptions enumValueOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(enumValueOptions);
        }

        public static EnumValueOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumValueOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static EnumValueOptions parseFrom(ByteString byteString) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static EnumValueOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static EnumValueOptions parseFrom(byte[] bArr) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static EnumValueOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static EnumValueOptions parseFrom(InputStream inputStream) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static EnumValueOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static EnumValueOptions parseFrom(CodedInputStream codedInputStream) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static EnumValueOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (EnumValueOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FeatureSet extends GeneratedMessageLite.ExtendableMessage<FeatureSet, Builder> implements FeatureSetOrBuilder {
        private static final FeatureSet DEFAULT_INSTANCE;
        public static final int ENUM_TYPE_FIELD_NUMBER = 2;
        public static final int FIELD_PRESENCE_FIELD_NUMBER = 1;
        public static final int JSON_FORMAT_FIELD_NUMBER = 6;
        public static final int MESSAGE_ENCODING_FIELD_NUMBER = 5;
        private static volatile Parser<FeatureSet> PARSER = null;
        public static final int REPEATED_FIELD_ENCODING_FIELD_NUMBER = 3;
        public static final int UTF8_VALIDATION_FIELD_NUMBER = 4;
        private int bitField0_;
        private int enumType_;
        private int fieldPresence_;
        private int jsonFormat_;
        private byte memoizedIsInitialized = 2;
        private int messageEncoding_;
        private int repeatedFieldEncoding_;
        private int utf8Validation_;

        static {
            FeatureSet featureSet = new FeatureSet();
            DEFAULT_INSTANCE = featureSet;
            GeneratedMessageLite.registerDefaultInstance(FeatureSet.class, featureSet);
        }

        private FeatureSet() {
        }

        public static FeatureSet getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static FeatureSet parseDelimitedFrom(InputStream inputStream) {
            return (FeatureSet) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FeatureSet parseFrom(ByteBuffer byteBuffer) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FeatureSet> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FeatureSet();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0006\u0000\u0001\u0001\u0006\u0006\u0000\u0000\u0000\u0001᠌\u0000\u0002᠌\u0001\u0003᠌\u0002\u0004᠌\u0003\u0005᠌\u0004\u0006᠌\u0005", new Object[]{"bitField0_", "fieldPresence_", FieldPresence.internalGetVerifier(), "enumType_", EnumType.internalGetVerifier(), "repeatedFieldEncoding_", RepeatedFieldEncoding.internalGetVerifier(), "utf8Validation_", Utf8Validation.internalGetVerifier(), "messageEncoding_", MessageEncoding.internalGetVerifier(), "jsonFormat_", JsonFormat.internalGetVerifier()});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FeatureSet> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FeatureSet.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public EnumType getEnumType() {
            EnumType enumTypeForNumber = EnumType.forNumber(this.enumType_);
            return enumTypeForNumber == null ? EnumType.ENUM_TYPE_UNKNOWN : enumTypeForNumber;
        }

        public FieldPresence getFieldPresence() {
            FieldPresence fieldPresenceForNumber = FieldPresence.forNumber(this.fieldPresence_);
            return fieldPresenceForNumber == null ? FieldPresence.FIELD_PRESENCE_UNKNOWN : fieldPresenceForNumber;
        }

        public JsonFormat getJsonFormat() {
            JsonFormat jsonFormatForNumber = JsonFormat.forNumber(this.jsonFormat_);
            return jsonFormatForNumber == null ? JsonFormat.JSON_FORMAT_UNKNOWN : jsonFormatForNumber;
        }

        public MessageEncoding getMessageEncoding() {
            MessageEncoding messageEncodingForNumber = MessageEncoding.forNumber(this.messageEncoding_);
            return messageEncodingForNumber == null ? MessageEncoding.MESSAGE_ENCODING_UNKNOWN : messageEncodingForNumber;
        }

        public RepeatedFieldEncoding getRepeatedFieldEncoding() {
            RepeatedFieldEncoding repeatedFieldEncodingForNumber = RepeatedFieldEncoding.forNumber(this.repeatedFieldEncoding_);
            return repeatedFieldEncodingForNumber == null ? RepeatedFieldEncoding.REPEATED_FIELD_ENCODING_UNKNOWN : repeatedFieldEncodingForNumber;
        }

        public Utf8Validation getUtf8Validation() {
            Utf8Validation utf8ValidationForNumber = Utf8Validation.forNumber(this.utf8Validation_);
            return utf8ValidationForNumber == null ? Utf8Validation.UTF8_VALIDATION_UNKNOWN : utf8ValidationForNumber;
        }

        public boolean hasEnumType() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasFieldPresence() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasJsonFormat() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasMessageEncoding() {
            return (this.bitField0_ & 16) != 0;
        }

        public boolean hasRepeatedFieldEncoding() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasUtf8Validation() {
            return (this.bitField0_ & 8) != 0;
        }

        public final void o() {
            this.bitField0_ &= -3;
            this.enumType_ = 0;
        }

        public final void p() {
            this.bitField0_ &= -2;
            this.fieldPresence_ = 0;
        }

        public final void q() {
            this.bitField0_ &= -33;
            this.jsonFormat_ = 0;
        }

        public final void r() {
            this.bitField0_ &= -17;
            this.messageEncoding_ = 0;
        }

        public final void s() {
            this.bitField0_ &= -5;
            this.repeatedFieldEncoding_ = 0;
        }

        public final void t() {
            this.bitField0_ &= -9;
            this.utf8Validation_ = 0;
        }

        public final void u(EnumType enumType) {
            this.enumType_ = enumType.getNumber();
            this.bitField0_ |= 2;
        }

        public final void v(FieldPresence fieldPresence) {
            this.fieldPresence_ = fieldPresence.getNumber();
            this.bitField0_ |= 1;
        }

        public final void w(JsonFormat jsonFormat) {
            this.jsonFormat_ = jsonFormat.getNumber();
            this.bitField0_ |= 32;
        }

        public final void x(MessageEncoding messageEncoding) {
            this.messageEncoding_ = messageEncoding.getNumber();
            this.bitField0_ |= 16;
        }

        public final void y(RepeatedFieldEncoding repeatedFieldEncoding) {
            this.repeatedFieldEncoding_ = repeatedFieldEncoding.getNumber();
            this.bitField0_ |= 4;
        }

        public final void z(Utf8Validation utf8Validation) {
            this.utf8Validation_ = utf8Validation.getNumber();
            this.bitField0_ |= 8;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<FeatureSet, Builder> implements FeatureSetOrBuilder {
            private Builder() {
                super(FeatureSet.DEFAULT_INSTANCE);
            }

            public Builder clearEnumType() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.o();
                return this;
            }

            public Builder clearFieldPresence() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.p();
                return this;
            }

            public Builder clearJsonFormat() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.q();
                return this;
            }

            public Builder clearMessageEncoding() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.r();
                return this;
            }

            public Builder clearRepeatedFieldEncoding() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.s();
                return this;
            }

            public Builder clearUtf8Validation() {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.t();
                return this;
            }

            public EnumType getEnumType() {
                return ((FeatureSet) this.instance).getEnumType();
            }

            public FieldPresence getFieldPresence() {
                return ((FeatureSet) this.instance).getFieldPresence();
            }

            public JsonFormat getJsonFormat() {
                return ((FeatureSet) this.instance).getJsonFormat();
            }

            public MessageEncoding getMessageEncoding() {
                return ((FeatureSet) this.instance).getMessageEncoding();
            }

            public RepeatedFieldEncoding getRepeatedFieldEncoding() {
                return ((FeatureSet) this.instance).getRepeatedFieldEncoding();
            }

            public Utf8Validation getUtf8Validation() {
                return ((FeatureSet) this.instance).getUtf8Validation();
            }

            public boolean hasEnumType() {
                return ((FeatureSet) this.instance).hasEnumType();
            }

            public boolean hasFieldPresence() {
                return ((FeatureSet) this.instance).hasFieldPresence();
            }

            public boolean hasJsonFormat() {
                return ((FeatureSet) this.instance).hasJsonFormat();
            }

            public boolean hasMessageEncoding() {
                return ((FeatureSet) this.instance).hasMessageEncoding();
            }

            public boolean hasRepeatedFieldEncoding() {
                return ((FeatureSet) this.instance).hasRepeatedFieldEncoding();
            }

            public boolean hasUtf8Validation() {
                return ((FeatureSet) this.instance).hasUtf8Validation();
            }

            public Builder setEnumType(EnumType enumType) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.u(enumType);
                return this;
            }

            public Builder setFieldPresence(FieldPresence fieldPresence) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.v(fieldPresence);
                return this;
            }

            public Builder setJsonFormat(JsonFormat jsonFormat) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.w(jsonFormat);
                return this;
            }

            public Builder setMessageEncoding(MessageEncoding messageEncoding) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.x(messageEncoding);
                return this;
            }

            public Builder setRepeatedFieldEncoding(RepeatedFieldEncoding repeatedFieldEncoding) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.y(repeatedFieldEncoding);
                return this;
            }

            public Builder setUtf8Validation(Utf8Validation utf8Validation) {
                copyOnWrite();
                FeatureSet featureSet = (FeatureSet) this.instance;
                int i = FeatureSet.FIELD_PRESENCE_FIELD_NUMBER;
                featureSet.z(utf8Validation);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum EnumType implements Internal.EnumLite {
            ENUM_TYPE_UNKNOWN(0),
            OPEN(1),
            CLOSED(2);

            public static final int CLOSED_VALUE = 2;
            public static final int ENUM_TYPE_UNKNOWN_VALUE = 0;
            public static final int OPEN_VALUE = 1;
            public static final e0 b = new e0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            EnumType(int i) {
                this.a = i;
            }

            public static EnumType forNumber(int i) {
                if (i == 0) {
                    return ENUM_TYPE_UNKNOWN;
                }
                if (i == 1) {
                    return OPEN;
                }
                if (i != 2) {
                    return null;
                }
                return CLOSED;
            }

            public static Internal.EnumLiteMap<EnumType> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return f0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static EnumType valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum FieldPresence implements Internal.EnumLite {
            FIELD_PRESENCE_UNKNOWN(0),
            EXPLICIT(1),
            IMPLICIT(2),
            LEGACY_REQUIRED(3);

            public static final int EXPLICIT_VALUE = 1;
            public static final int FIELD_PRESENCE_UNKNOWN_VALUE = 0;
            public static final int IMPLICIT_VALUE = 2;
            public static final int LEGACY_REQUIRED_VALUE = 3;
            public static final g0 b = new g0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            FieldPresence(int i) {
                this.a = i;
            }

            public static FieldPresence forNumber(int i) {
                if (i == 0) {
                    return FIELD_PRESENCE_UNKNOWN;
                }
                if (i == 1) {
                    return EXPLICIT;
                }
                if (i == 2) {
                    return IMPLICIT;
                }
                if (i != 3) {
                    return null;
                }
                return LEGACY_REQUIRED;
            }

            public static Internal.EnumLiteMap<FieldPresence> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return h0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static FieldPresence valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum JsonFormat implements Internal.EnumLite {
            JSON_FORMAT_UNKNOWN(0),
            ALLOW(1),
            LEGACY_BEST_EFFORT(2);

            public static final int ALLOW_VALUE = 1;
            public static final int JSON_FORMAT_UNKNOWN_VALUE = 0;
            public static final int LEGACY_BEST_EFFORT_VALUE = 2;
            public static final i0 b = new i0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            JsonFormat(int i) {
                this.a = i;
            }

            public static JsonFormat forNumber(int i) {
                if (i == 0) {
                    return JSON_FORMAT_UNKNOWN;
                }
                if (i == 1) {
                    return ALLOW;
                }
                if (i != 2) {
                    return null;
                }
                return LEGACY_BEST_EFFORT;
            }

            public static Internal.EnumLiteMap<JsonFormat> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return j0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static JsonFormat valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum MessageEncoding implements Internal.EnumLite {
            MESSAGE_ENCODING_UNKNOWN(0),
            LENGTH_PREFIXED(1),
            DELIMITED(2);

            public static final int DELIMITED_VALUE = 2;
            public static final int LENGTH_PREFIXED_VALUE = 1;
            public static final int MESSAGE_ENCODING_UNKNOWN_VALUE = 0;
            public static final k0 b = new k0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            MessageEncoding(int i) {
                this.a = i;
            }

            public static MessageEncoding forNumber(int i) {
                if (i == 0) {
                    return MESSAGE_ENCODING_UNKNOWN;
                }
                if (i == 1) {
                    return LENGTH_PREFIXED;
                }
                if (i != 2) {
                    return null;
                }
                return DELIMITED;
            }

            public static Internal.EnumLiteMap<MessageEncoding> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return l0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static MessageEncoding valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum RepeatedFieldEncoding implements Internal.EnumLite {
            REPEATED_FIELD_ENCODING_UNKNOWN(0),
            PACKED(1),
            EXPANDED(2);

            public static final int EXPANDED_VALUE = 2;
            public static final int PACKED_VALUE = 1;
            public static final int REPEATED_FIELD_ENCODING_UNKNOWN_VALUE = 0;
            public static final m0 b = new m0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            RepeatedFieldEncoding(int i) {
                this.a = i;
            }

            public static RepeatedFieldEncoding forNumber(int i) {
                if (i == 0) {
                    return REPEATED_FIELD_ENCODING_UNKNOWN;
                }
                if (i == 1) {
                    return PACKED;
                }
                if (i != 2) {
                    return null;
                }
                return EXPANDED;
            }

            public static Internal.EnumLiteMap<RepeatedFieldEncoding> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return n0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static RepeatedFieldEncoding valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum Utf8Validation implements Internal.EnumLite {
            UTF8_VALIDATION_UNKNOWN(0),
            VERIFY(2),
            NONE(3);

            public static final int NONE_VALUE = 3;
            public static final int UTF8_VALIDATION_UNKNOWN_VALUE = 0;
            public static final int VERIFY_VALUE = 2;
            public static final o0 b = new o0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            Utf8Validation(int i) {
                this.a = i;
            }

            public static Utf8Validation forNumber(int i) {
                if (i == 0) {
                    return UTF8_VALIDATION_UNKNOWN;
                }
                if (i == 2) {
                    return VERIFY;
                }
                if (i != 3) {
                    return null;
                }
                return NONE;
            }

            public static Internal.EnumLiteMap<Utf8Validation> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return p0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static Utf8Validation valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(FeatureSet featureSet) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(featureSet);
        }

        public static FeatureSet parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FeatureSet parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FeatureSet parseFrom(ByteString byteString) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FeatureSet parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FeatureSet parseFrom(byte[] bArr) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FeatureSet parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FeatureSet parseFrom(InputStream inputStream) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FeatureSet parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FeatureSet parseFrom(CodedInputStream codedInputStream) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FeatureSet parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FeatureSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FieldDescriptorProto extends GeneratedMessageLite<FieldDescriptorProto, Builder> implements FieldDescriptorProtoOrBuilder {
        private static final FieldDescriptorProto DEFAULT_INSTANCE;
        public static final int DEFAULT_VALUE_FIELD_NUMBER = 7;
        public static final int EXTENDEE_FIELD_NUMBER = 2;
        public static final int JSON_NAME_FIELD_NUMBER = 10;
        public static final int LABEL_FIELD_NUMBER = 4;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int NUMBER_FIELD_NUMBER = 3;
        public static final int ONEOF_INDEX_FIELD_NUMBER = 9;
        public static final int OPTIONS_FIELD_NUMBER = 8;
        private static volatile Parser<FieldDescriptorProto> PARSER = null;
        public static final int PROTO3_OPTIONAL_FIELD_NUMBER = 17;
        public static final int TYPE_FIELD_NUMBER = 5;
        public static final int TYPE_NAME_FIELD_NUMBER = 6;
        private int bitField0_;
        private int number_;
        private int oneofIndex_;
        private FieldOptions options_;
        private boolean proto3Optional_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private int label_ = 1;
        private int type_ = 1;
        private String typeName_ = "";
        private String extendee_ = "";
        private String defaultValue_ = "";
        private String jsonName_ = "";

        static {
            FieldDescriptorProto fieldDescriptorProto = new FieldDescriptorProto();
            DEFAULT_INSTANCE = fieldDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(FieldDescriptorProto.class, fieldDescriptorProto);
        }

        private FieldDescriptorProto() {
        }

        public static FieldDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static FieldDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FieldDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FieldDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(ByteString byteString) {
            this.extendee_ = byteString.toStringUtf8();
            this.bitField0_ |= 32;
        }

        public final void B(String str) {
            str.getClass();
            this.bitField0_ |= 256;
            this.jsonName_ = str;
        }

        public final void C(ByteString byteString) {
            this.jsonName_ = byteString.toStringUtf8();
            this.bitField0_ |= 256;
        }

        public final void D(Label label) {
            this.label_ = label.getNumber();
            this.bitField0_ |= 4;
        }

        public final void E(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void F(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void G(int i) {
            this.bitField0_ |= 2;
            this.number_ = i;
        }

        public final void H(int i) {
            this.bitField0_ |= 128;
            this.oneofIndex_ = i;
        }

        public final void I(FieldOptions fieldOptions) {
            fieldOptions.getClass();
            this.options_ = fieldOptions;
            this.bitField0_ |= 512;
        }

        public final void J(boolean z) {
            this.bitField0_ |= 1024;
            this.proto3Optional_ = z;
        }

        public final void K(Type type) {
            this.type_ = type.getNumber();
            this.bitField0_ |= 8;
        }

        public final void L(String str) {
            str.getClass();
            this.bitField0_ |= 16;
            this.typeName_ = str;
        }

        public final void M(ByteString byteString) {
            this.typeName_ = byteString.toStringUtf8();
            this.bitField0_ |= 16;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FieldDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u000b\u0000\u0001\u0001\u0011\u000b\u0000\u0000\u0001\u0001ဈ\u0000\u0002ဈ\u0005\u0003င\u0001\u0004᠌\u0002\u0005᠌\u0003\u0006ဈ\u0004\u0007ဈ\u0006\bᐉ\t\tင\u0007\nဈ\b\u0011ဇ\n", new Object[]{"bitField0_", "name_", "extendee_", "number_", "label_", Label.internalGetVerifier(), "type_", Type.internalGetVerifier(), "typeName_", "defaultValue_", "options_", "oneofIndex_", "jsonName_", "proto3Optional_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FieldDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FieldDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public String getDefaultValue() {
            return this.defaultValue_;
        }

        public ByteString getDefaultValueBytes() {
            return ByteString.copyFromUtf8(this.defaultValue_);
        }

        public String getExtendee() {
            return this.extendee_;
        }

        public ByteString getExtendeeBytes() {
            return ByteString.copyFromUtf8(this.extendee_);
        }

        public String getJsonName() {
            return this.jsonName_;
        }

        public ByteString getJsonNameBytes() {
            return ByteString.copyFromUtf8(this.jsonName_);
        }

        public Label getLabel() {
            Label labelForNumber = Label.forNumber(this.label_);
            return labelForNumber == null ? Label.LABEL_OPTIONAL : labelForNumber;
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public int getNumber() {
            return this.number_;
        }

        public int getOneofIndex() {
            return this.oneofIndex_;
        }

        public FieldOptions getOptions() {
            FieldOptions fieldOptions = this.options_;
            return fieldOptions == null ? FieldOptions.getDefaultInstance() : fieldOptions;
        }

        public boolean getProto3Optional() {
            return this.proto3Optional_;
        }

        public Type getType() {
            Type typeForNumber = Type.forNumber(this.type_);
            return typeForNumber == null ? Type.TYPE_DOUBLE : typeForNumber;
        }

        public String getTypeName() {
            return this.typeName_;
        }

        public ByteString getTypeNameBytes() {
            return ByteString.copyFromUtf8(this.typeName_);
        }

        public boolean hasDefaultValue() {
            return (this.bitField0_ & 64) != 0;
        }

        public boolean hasExtendee() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasJsonName() {
            return (this.bitField0_ & 256) != 0;
        }

        public boolean hasLabel() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasNumber() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasOneofIndex() {
            return (this.bitField0_ & 128) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 512) != 0;
        }

        public boolean hasProto3Optional() {
            return (this.bitField0_ & 1024) != 0;
        }

        public boolean hasType() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasTypeName() {
            return (this.bitField0_ & 16) != 0;
        }

        public final void l() {
            this.bitField0_ &= -65;
            this.defaultValue_ = getDefaultInstance().getDefaultValue();
        }

        public final void m() {
            this.bitField0_ &= -33;
            this.extendee_ = getDefaultInstance().getExtendee();
        }

        public final void n() {
            this.bitField0_ &= -257;
            this.jsonName_ = getDefaultInstance().getJsonName();
        }

        public final void o() {
            this.bitField0_ &= -5;
            this.label_ = 1;
        }

        public final void p() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void q() {
            this.bitField0_ &= -3;
            this.number_ = 0;
        }

        public final void r() {
            this.bitField0_ &= -129;
            this.oneofIndex_ = 0;
        }

        public final void s() {
            this.options_ = null;
            this.bitField0_ &= -513;
        }

        public final void t() {
            this.bitField0_ &= -1025;
            this.proto3Optional_ = false;
        }

        public final void u() {
            this.bitField0_ &= -9;
            this.type_ = 1;
        }

        public final void v() {
            this.bitField0_ &= -17;
            this.typeName_ = getDefaultInstance().getTypeName();
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void w(FieldOptions fieldOptions) {
            fieldOptions.getClass();
            FieldOptions fieldOptions2 = this.options_;
            if (fieldOptions2 == null || fieldOptions2 == FieldOptions.getDefaultInstance()) {
                this.options_ = fieldOptions;
            } else {
                this.options_ = ((FieldOptions.Builder) FieldOptions.newBuilder(this.options_).mergeFrom(fieldOptions)).buildPartial();
            }
            this.bitField0_ |= 512;
        }

        public final void x(String str) {
            str.getClass();
            this.bitField0_ |= 64;
            this.defaultValue_ = str;
        }

        public final void y(ByteString byteString) {
            this.defaultValue_ = byteString.toStringUtf8();
            this.bitField0_ |= 64;
        }

        public final void z(String str) {
            str.getClass();
            this.bitField0_ |= 32;
            this.extendee_ = str;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<FieldDescriptorProto, Builder> implements FieldDescriptorProtoOrBuilder {
            private Builder() {
                super(FieldDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder clearDefaultValue() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.l();
                return this;
            }

            public Builder clearExtendee() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.m();
                return this;
            }

            public Builder clearJsonName() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.n();
                return this;
            }

            public Builder clearLabel() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.o();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.p();
                return this;
            }

            public Builder clearNumber() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.q();
                return this;
            }

            public Builder clearOneofIndex() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.r();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.s();
                return this;
            }

            public Builder clearProto3Optional() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.t();
                return this;
            }

            public Builder clearType() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.u();
                return this;
            }

            public Builder clearTypeName() {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.v();
                return this;
            }

            public String getDefaultValue() {
                return ((FieldDescriptorProto) this.instance).getDefaultValue();
            }

            public ByteString getDefaultValueBytes() {
                return ((FieldDescriptorProto) this.instance).getDefaultValueBytes();
            }

            public String getExtendee() {
                return ((FieldDescriptorProto) this.instance).getExtendee();
            }

            public ByteString getExtendeeBytes() {
                return ((FieldDescriptorProto) this.instance).getExtendeeBytes();
            }

            public String getJsonName() {
                return ((FieldDescriptorProto) this.instance).getJsonName();
            }

            public ByteString getJsonNameBytes() {
                return ((FieldDescriptorProto) this.instance).getJsonNameBytes();
            }

            public Label getLabel() {
                return ((FieldDescriptorProto) this.instance).getLabel();
            }

            public String getName() {
                return ((FieldDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((FieldDescriptorProto) this.instance).getNameBytes();
            }

            public int getNumber() {
                return ((FieldDescriptorProto) this.instance).getNumber();
            }

            public int getOneofIndex() {
                return ((FieldDescriptorProto) this.instance).getOneofIndex();
            }

            public FieldOptions getOptions() {
                return ((FieldDescriptorProto) this.instance).getOptions();
            }

            public boolean getProto3Optional() {
                return ((FieldDescriptorProto) this.instance).getProto3Optional();
            }

            public Type getType() {
                return ((FieldDescriptorProto) this.instance).getType();
            }

            public String getTypeName() {
                return ((FieldDescriptorProto) this.instance).getTypeName();
            }

            public ByteString getTypeNameBytes() {
                return ((FieldDescriptorProto) this.instance).getTypeNameBytes();
            }

            public boolean hasDefaultValue() {
                return ((FieldDescriptorProto) this.instance).hasDefaultValue();
            }

            public boolean hasExtendee() {
                return ((FieldDescriptorProto) this.instance).hasExtendee();
            }

            public boolean hasJsonName() {
                return ((FieldDescriptorProto) this.instance).hasJsonName();
            }

            public boolean hasLabel() {
                return ((FieldDescriptorProto) this.instance).hasLabel();
            }

            public boolean hasName() {
                return ((FieldDescriptorProto) this.instance).hasName();
            }

            public boolean hasNumber() {
                return ((FieldDescriptorProto) this.instance).hasNumber();
            }

            public boolean hasOneofIndex() {
                return ((FieldDescriptorProto) this.instance).hasOneofIndex();
            }

            public boolean hasOptions() {
                return ((FieldDescriptorProto) this.instance).hasOptions();
            }

            public boolean hasProto3Optional() {
                return ((FieldDescriptorProto) this.instance).hasProto3Optional();
            }

            public boolean hasType() {
                return ((FieldDescriptorProto) this.instance).hasType();
            }

            public boolean hasTypeName() {
                return ((FieldDescriptorProto) this.instance).hasTypeName();
            }

            public Builder mergeOptions(FieldOptions fieldOptions) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.w(fieldOptions);
                return this;
            }

            public Builder setDefaultValue(String str) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.x(str);
                return this;
            }

            public Builder setDefaultValueBytes(ByteString byteString) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.y(byteString);
                return this;
            }

            public Builder setExtendee(String str) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.z(str);
                return this;
            }

            public Builder setExtendeeBytes(ByteString byteString) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.A(byteString);
                return this;
            }

            public Builder setJsonName(String str) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.B(str);
                return this;
            }

            public Builder setJsonNameBytes(ByteString byteString) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.C(byteString);
                return this;
            }

            public Builder setLabel(Label label) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.D(label);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.E(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.F(byteString);
                return this;
            }

            public Builder setNumber(int i) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i2 = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.G(i);
                return this;
            }

            public Builder setOneofIndex(int i) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i2 = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.H(i);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(FieldOptions.Builder builder) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                FieldOptions fieldOptions = (FieldOptions) builder.build();
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.I(fieldOptions);
                return this;
            }

            public Builder setProto3Optional(boolean z) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.J(z);
                return this;
            }

            public Builder setType(Type type) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.K(type);
                return this;
            }

            public Builder setTypeName(String str) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.L(str);
                return this;
            }

            public Builder setTypeNameBytes(ByteString byteString) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.M(byteString);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder setOptions(FieldOptions fieldOptions) {
                copyOnWrite();
                FieldDescriptorProto fieldDescriptorProto = (FieldDescriptorProto) this.instance;
                int i = FieldDescriptorProto.NAME_FIELD_NUMBER;
                fieldDescriptorProto.I(fieldOptions);
                return this;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum Label implements Internal.EnumLite {
            LABEL_OPTIONAL(1),
            LABEL_REPEATED(3),
            LABEL_REQUIRED(2);

            public static final int LABEL_OPTIONAL_VALUE = 1;
            public static final int LABEL_REPEATED_VALUE = 3;
            public static final int LABEL_REQUIRED_VALUE = 2;
            public static final q0 b = new q0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            Label(int i) {
                this.a = i;
            }

            public static Label forNumber(int i) {
                if (i == 1) {
                    return LABEL_OPTIONAL;
                }
                if (i == 2) {
                    return LABEL_REQUIRED;
                }
                if (i != 3) {
                    return null;
                }
                return LABEL_REPEATED;
            }

            public static Internal.EnumLiteMap<Label> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return r0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static Label valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum Type implements Internal.EnumLite {
            TYPE_DOUBLE(1),
            TYPE_FLOAT(2),
            TYPE_INT64(3),
            TYPE_UINT64(4),
            TYPE_INT32(5),
            TYPE_FIXED64(6),
            TYPE_FIXED32(7),
            TYPE_BOOL(8),
            TYPE_STRING(9),
            TYPE_GROUP(10),
            TYPE_MESSAGE(11),
            TYPE_BYTES(12),
            TYPE_UINT32(13),
            TYPE_ENUM(14),
            TYPE_SFIXED32(15),
            TYPE_SFIXED64(16),
            TYPE_SINT32(17),
            TYPE_SINT64(18);

            public static final int TYPE_BOOL_VALUE = 8;
            public static final int TYPE_BYTES_VALUE = 12;
            public static final int TYPE_DOUBLE_VALUE = 1;
            public static final int TYPE_ENUM_VALUE = 14;
            public static final int TYPE_FIXED32_VALUE = 7;
            public static final int TYPE_FIXED64_VALUE = 6;
            public static final int TYPE_FLOAT_VALUE = 2;
            public static final int TYPE_GROUP_VALUE = 10;
            public static final int TYPE_INT32_VALUE = 5;
            public static final int TYPE_INT64_VALUE = 3;
            public static final int TYPE_MESSAGE_VALUE = 11;
            public static final int TYPE_SFIXED32_VALUE = 15;
            public static final int TYPE_SFIXED64_VALUE = 16;
            public static final int TYPE_SINT32_VALUE = 17;
            public static final int TYPE_SINT64_VALUE = 18;
            public static final int TYPE_STRING_VALUE = 9;
            public static final int TYPE_UINT32_VALUE = 13;
            public static final int TYPE_UINT64_VALUE = 4;
            public static final s0 b = new s0();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            Type(int i) {
                this.a = i;
            }

            public static Type forNumber(int i) {
                switch (i) {
                    case 1:
                        return TYPE_DOUBLE;
                    case 2:
                        return TYPE_FLOAT;
                    case 3:
                        return TYPE_INT64;
                    case 4:
                        return TYPE_UINT64;
                    case 5:
                        return TYPE_INT32;
                    case 6:
                        return TYPE_FIXED64;
                    case 7:
                        return TYPE_FIXED32;
                    case 8:
                        return TYPE_BOOL;
                    case 9:
                        return TYPE_STRING;
                    case 10:
                        return TYPE_GROUP;
                    case 11:
                        return TYPE_MESSAGE;
                    case 12:
                        return TYPE_BYTES;
                    case 13:
                        return TYPE_UINT32;
                    case 14:
                        return TYPE_ENUM;
                    case 15:
                        return TYPE_SFIXED32;
                    case 16:
                        return TYPE_SFIXED64;
                    case 17:
                        return TYPE_SINT32;
                    case 18:
                        return TYPE_SINT64;
                    default:
                        return null;
                }
            }

            public static Internal.EnumLiteMap<Type> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return t0.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static Type valueOf(int i) {
                return forNumber(i);
            }
        }

        public static Builder newBuilder(FieldDescriptorProto fieldDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(fieldDescriptorProto);
        }

        public static FieldDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FieldDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FieldDescriptorProto parseFrom(ByteString byteString) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FieldDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FieldDescriptorProto parseFrom(byte[] bArr) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FieldDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FieldDescriptorProto parseFrom(InputStream inputStream) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FieldDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FieldDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FieldDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FieldDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FileDescriptorProto extends GeneratedMessageLite<FileDescriptorProto, Builder> implements FileDescriptorProtoOrBuilder {
        private static final FileDescriptorProto DEFAULT_INSTANCE;
        public static final int DEPENDENCY_FIELD_NUMBER = 3;
        public static final int EDITION_FIELD_NUMBER = 14;
        public static final int ENUM_TYPE_FIELD_NUMBER = 5;
        public static final int EXTENSION_FIELD_NUMBER = 7;
        public static final int MESSAGE_TYPE_FIELD_NUMBER = 4;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int OPTIONS_FIELD_NUMBER = 8;
        public static final int PACKAGE_FIELD_NUMBER = 2;
        private static volatile Parser<FileDescriptorProto> PARSER = null;
        public static final int PUBLIC_DEPENDENCY_FIELD_NUMBER = 10;
        public static final int SERVICE_FIELD_NUMBER = 6;
        public static final int SOURCE_CODE_INFO_FIELD_NUMBER = 9;
        public static final int SYNTAX_FIELD_NUMBER = 12;
        public static final int WEAK_DEPENDENCY_FIELD_NUMBER = 11;
        private int bitField0_;
        private int edition_;
        private FileOptions options_;
        private SourceCodeInfo sourceCodeInfo_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private String package_ = "";
        private Internal.ProtobufList<String> dependency_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.IntList publicDependency_ = GeneratedMessageLite.emptyIntList();
        private Internal.IntList weakDependency_ = GeneratedMessageLite.emptyIntList();
        private Internal.ProtobufList<DescriptorProto> messageType_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<EnumDescriptorProto> enumType_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<ServiceDescriptorProto> service_ = GeneratedMessageLite.emptyProtobufList();
        private Internal.ProtobufList<FieldDescriptorProto> extension_ = GeneratedMessageLite.emptyProtobufList();
        private String syntax_ = "";

        static {
            FileDescriptorProto fileDescriptorProto = new FileDescriptorProto();
            DEFAULT_INSTANCE = fileDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(FileDescriptorProto.class, fileDescriptorProto);
        }

        private FileDescriptorProto() {
        }

        public static FileDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static FileDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (FileDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FileDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(int i) {
            Internal.IntList intList = this.publicDependency_;
            if (!intList.isModifiable()) {
                this.publicDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.publicDependency_.c(i);
        }

        public final void B(int i, ServiceDescriptorProto serviceDescriptorProto) {
            serviceDescriptorProto.getClass();
            V();
            this.service_.add(i, serviceDescriptorProto);
        }

        public final void C(ServiceDescriptorProto serviceDescriptorProto) {
            serviceDescriptorProto.getClass();
            V();
            this.service_.add(serviceDescriptorProto);
        }

        public final void D(int i) {
            Internal.IntList intList = this.weakDependency_;
            if (!intList.isModifiable()) {
                this.weakDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.weakDependency_.c(i);
        }

        public final void E() {
            this.dependency_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void F() {
            this.bitField0_ &= -33;
            this.edition_ = 0;
        }

        public final void G() {
            this.enumType_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void H() {
            this.extension_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void I() {
            this.messageType_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void J() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void K() {
            this.options_ = null;
            this.bitField0_ &= -5;
        }

        public final void L() {
            this.bitField0_ &= -3;
            this.package_ = getDefaultInstance().getPackage();
        }

        public final void M() {
            this.publicDependency_ = GeneratedMessageLite.emptyIntList();
        }

        public final void N() {
            this.service_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void O() {
            this.sourceCodeInfo_ = null;
            this.bitField0_ &= -9;
        }

        public final void P() {
            this.bitField0_ &= -17;
            this.syntax_ = getDefaultInstance().getSyntax();
        }

        public final void Q() {
            this.weakDependency_ = GeneratedMessageLite.emptyIntList();
        }

        public final void R() {
            Internal.ProtobufList<String> protobufList = this.dependency_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.dependency_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void S() {
            Internal.ProtobufList<EnumDescriptorProto> protobufList = this.enumType_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.enumType_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void T() {
            Internal.ProtobufList<FieldDescriptorProto> protobufList = this.extension_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.extension_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void U() {
            Internal.ProtobufList<DescriptorProto> protobufList = this.messageType_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.messageType_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void V() {
            Internal.ProtobufList<ServiceDescriptorProto> protobufList = this.service_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.service_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void W(FileOptions fileOptions) {
            fileOptions.getClass();
            FileOptions fileOptions2 = this.options_;
            if (fileOptions2 == null || fileOptions2 == FileOptions.getDefaultInstance()) {
                this.options_ = fileOptions;
            } else {
                this.options_ = ((FileOptions.Builder) FileOptions.newBuilder(this.options_).mergeFrom(fileOptions)).buildPartial();
            }
            this.bitField0_ |= 4;
        }

        public final void X(SourceCodeInfo sourceCodeInfo) {
            sourceCodeInfo.getClass();
            SourceCodeInfo sourceCodeInfo2 = this.sourceCodeInfo_;
            if (sourceCodeInfo2 == null || sourceCodeInfo2 == SourceCodeInfo.getDefaultInstance()) {
                this.sourceCodeInfo_ = sourceCodeInfo;
            } else {
                this.sourceCodeInfo_ = SourceCodeInfo.newBuilder(this.sourceCodeInfo_).mergeFrom(sourceCodeInfo).buildPartial();
            }
            this.bitField0_ |= 8;
        }

        public final void Y(int i) {
            S();
            this.enumType_.remove(i);
        }

        public final void Z(int i) {
            T();
            this.extension_.remove(i);
        }

        public final void a0(int i) {
            U();
            this.messageType_.remove(i);
        }

        public final void b0(int i) {
            V();
            this.service_.remove(i);
        }

        public final void c0(int i, String str) {
            str.getClass();
            R();
            this.dependency_.set(i, str);
        }

        public final void d0(Edition edition) {
            this.edition_ = edition.getNumber();
            this.bitField0_ |= 32;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FileDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\r\u0000\u0001\u0001\u000e\r\u0000\u0007\u0005\u0001ဈ\u0000\u0002ဈ\u0001\u0003\u001a\u0004Л\u0005Л\u0006Л\u0007Л\bᐉ\u0002\tဉ\u0003\n\u0016\u000b\u0016\fဈ\u0004\u000e᠌\u0005", new Object[]{"bitField0_", "name_", "package_", "dependency_", "messageType_", DescriptorProto.class, "enumType_", EnumDescriptorProto.class, "service_", ServiceDescriptorProto.class, "extension_", FieldDescriptorProto.class, "options_", "sourceCodeInfo_", "publicDependency_", "weakDependency_", "syntax_", "edition_", Edition.internalGetVerifier()});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FileDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FileDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public final void e0(int i, EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            S();
            this.enumType_.set(i, enumDescriptorProto);
        }

        public final void f0(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            T();
            this.extension_.set(i, fieldDescriptorProto);
        }

        public final void g0(int i, DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            U();
            this.messageType_.set(i, descriptorProto);
        }

        public String getDependency(int i) {
            return this.dependency_.get(i);
        }

        public ByteString getDependencyBytes(int i) {
            return ByteString.copyFromUtf8(this.dependency_.get(i));
        }

        public int getDependencyCount() {
            return this.dependency_.size();
        }

        public List<String> getDependencyList() {
            return this.dependency_;
        }

        public Edition getEdition() {
            Edition editionForNumber = Edition.forNumber(this.edition_);
            return editionForNumber == null ? Edition.EDITION_UNKNOWN : editionForNumber;
        }

        public EnumDescriptorProto getEnumType(int i) {
            return this.enumType_.get(i);
        }

        public int getEnumTypeCount() {
            return this.enumType_.size();
        }

        public List<EnumDescriptorProto> getEnumTypeList() {
            return this.enumType_;
        }

        public EnumDescriptorProtoOrBuilder getEnumTypeOrBuilder(int i) {
            return this.enumType_.get(i);
        }

        public List<? extends EnumDescriptorProtoOrBuilder> getEnumTypeOrBuilderList() {
            return this.enumType_;
        }

        public FieldDescriptorProto getExtension(int i) {
            return this.extension_.get(i);
        }

        public int getExtensionCount() {
            return this.extension_.size();
        }

        public List<FieldDescriptorProto> getExtensionList() {
            return this.extension_;
        }

        public FieldDescriptorProtoOrBuilder getExtensionOrBuilder(int i) {
            return this.extension_.get(i);
        }

        public List<? extends FieldDescriptorProtoOrBuilder> getExtensionOrBuilderList() {
            return this.extension_;
        }

        public DescriptorProto getMessageType(int i) {
            return this.messageType_.get(i);
        }

        public int getMessageTypeCount() {
            return this.messageType_.size();
        }

        public List<DescriptorProto> getMessageTypeList() {
            return this.messageType_;
        }

        public DescriptorProtoOrBuilder getMessageTypeOrBuilder(int i) {
            return this.messageType_.get(i);
        }

        public List<? extends DescriptorProtoOrBuilder> getMessageTypeOrBuilderList() {
            return this.messageType_;
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public FileOptions getOptions() {
            FileOptions fileOptions = this.options_;
            return fileOptions == null ? FileOptions.getDefaultInstance() : fileOptions;
        }

        public String getPackage() {
            return this.package_;
        }

        public ByteString getPackageBytes() {
            return ByteString.copyFromUtf8(this.package_);
        }

        public int getPublicDependency(int i) {
            return this.publicDependency_.getInt(i);
        }

        public int getPublicDependencyCount() {
            return this.publicDependency_.size();
        }

        public List<Integer> getPublicDependencyList() {
            return this.publicDependency_;
        }

        public ServiceDescriptorProto getService(int i) {
            return this.service_.get(i);
        }

        public int getServiceCount() {
            return this.service_.size();
        }

        public List<ServiceDescriptorProto> getServiceList() {
            return this.service_;
        }

        public ServiceDescriptorProtoOrBuilder getServiceOrBuilder(int i) {
            return this.service_.get(i);
        }

        public List<? extends ServiceDescriptorProtoOrBuilder> getServiceOrBuilderList() {
            return this.service_;
        }

        public SourceCodeInfo getSourceCodeInfo() {
            SourceCodeInfo sourceCodeInfo = this.sourceCodeInfo_;
            return sourceCodeInfo == null ? SourceCodeInfo.getDefaultInstance() : sourceCodeInfo;
        }

        public String getSyntax() {
            return this.syntax_;
        }

        public ByteString getSyntaxBytes() {
            return ByteString.copyFromUtf8(this.syntax_);
        }

        public int getWeakDependency(int i) {
            return this.weakDependency_.getInt(i);
        }

        public int getWeakDependencyCount() {
            return this.weakDependency_.size();
        }

        public List<Integer> getWeakDependencyList() {
            return this.weakDependency_;
        }

        public final void h0(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public boolean hasEdition() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasPackage() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasSourceCodeInfo() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasSyntax() {
            return (this.bitField0_ & 16) != 0;
        }

        public final void i0(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void j0(FileOptions fileOptions) {
            fileOptions.getClass();
            this.options_ = fileOptions;
            this.bitField0_ |= 4;
        }

        public final void k0(String str) {
            str.getClass();
            this.bitField0_ |= 2;
            this.package_ = str;
        }

        public final void l(Iterable iterable) {
            R();
            AbstractMessageLite.addAll(iterable, this.dependency_);
        }

        public final void l0(ByteString byteString) {
            this.package_ = byteString.toStringUtf8();
            this.bitField0_ |= 2;
        }

        public final void m(Iterable iterable) {
            S();
            AbstractMessageLite.addAll(iterable, this.enumType_);
        }

        public final void m0(int i, int i2) {
            Internal.IntList intList = this.publicDependency_;
            if (!intList.isModifiable()) {
                this.publicDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.publicDependency_.b(i, i2);
        }

        public final void n(Iterable iterable) {
            T();
            AbstractMessageLite.addAll(iterable, this.extension_);
        }

        public final void n0(int i, ServiceDescriptorProto serviceDescriptorProto) {
            serviceDescriptorProto.getClass();
            V();
            this.service_.set(i, serviceDescriptorProto);
        }

        public final void o(Iterable iterable) {
            U();
            AbstractMessageLite.addAll(iterable, this.messageType_);
        }

        public final void o0(SourceCodeInfo sourceCodeInfo) {
            sourceCodeInfo.getClass();
            this.sourceCodeInfo_ = sourceCodeInfo;
            this.bitField0_ |= 8;
        }

        public final void p(Iterable iterable) {
            Internal.IntList intList = this.publicDependency_;
            if (!intList.isModifiable()) {
                this.publicDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            AbstractMessageLite.addAll(iterable, this.publicDependency_);
        }

        public final void p0(String str) {
            str.getClass();
            this.bitField0_ |= 16;
            this.syntax_ = str;
        }

        public final void q(Iterable iterable) {
            V();
            AbstractMessageLite.addAll(iterable, this.service_);
        }

        public final void q0(ByteString byteString) {
            this.syntax_ = byteString.toStringUtf8();
            this.bitField0_ |= 16;
        }

        public final void r(Iterable iterable) {
            Internal.IntList intList = this.weakDependency_;
            if (!intList.isModifiable()) {
                this.weakDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            AbstractMessageLite.addAll(iterable, this.weakDependency_);
        }

        public final void r0(int i, int i2) {
            Internal.IntList intList = this.weakDependency_;
            if (!intList.isModifiable()) {
                this.weakDependency_ = GeneratedMessageLite.mutableCopy(intList);
            }
            this.weakDependency_.b(i, i2);
        }

        public final void s(String str) {
            str.getClass();
            R();
            this.dependency_.add(str);
        }

        public final void t(ByteString byteString) {
            R();
            this.dependency_.add(byteString.toStringUtf8());
        }

        public final void u(int i, EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            S();
            this.enumType_.add(i, enumDescriptorProto);
        }

        public final void v(EnumDescriptorProto enumDescriptorProto) {
            enumDescriptorProto.getClass();
            S();
            this.enumType_.add(enumDescriptorProto);
        }

        public final void w(int i, FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            T();
            this.extension_.add(i, fieldDescriptorProto);
        }

        public final void x(FieldDescriptorProto fieldDescriptorProto) {
            fieldDescriptorProto.getClass();
            T();
            this.extension_.add(fieldDescriptorProto);
        }

        public final void y(int i, DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            U();
            this.messageType_.add(i, descriptorProto);
        }

        public final void z(DescriptorProto descriptorProto) {
            descriptorProto.getClass();
            U();
            this.messageType_.add(descriptorProto);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<FileDescriptorProto, Builder> implements FileDescriptorProtoOrBuilder {
            private Builder() {
                super(FileDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder addAllDependency(Iterable<String> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.l(iterable);
                return this;
            }

            public Builder addAllEnumType(Iterable<? extends EnumDescriptorProto> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.m(iterable);
                return this;
            }

            public Builder addAllExtension(Iterable<? extends FieldDescriptorProto> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.n(iterable);
                return this;
            }

            public Builder addAllMessageType(Iterable<? extends DescriptorProto> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.o(iterable);
                return this;
            }

            public Builder addAllPublicDependency(Iterable<? extends Integer> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.p(iterable);
                return this;
            }

            public Builder addAllService(Iterable<? extends ServiceDescriptorProto> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.q(iterable);
                return this;
            }

            public Builder addAllWeakDependency(Iterable<? extends Integer> iterable) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.r(iterable);
                return this;
            }

            public Builder addDependency(String str) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.s(str);
                return this;
            }

            public Builder addDependencyBytes(ByteString byteString) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.t(byteString);
                return this;
            }

            public Builder addEnumType(EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.v(enumDescriptorProtoBuild);
                return this;
            }

            public Builder addExtension(FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.x(fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addMessageType(DescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.z(descriptorProtoBuild);
                return this;
            }

            public Builder addPublicDependency(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.A(i);
                return this;
            }

            public Builder addService(ServiceDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                ServiceDescriptorProto serviceDescriptorProtoBuild = builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.C(serviceDescriptorProtoBuild);
                return this;
            }

            public Builder addWeakDependency(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.D(i);
                return this;
            }

            public Builder clearDependency() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.E();
                return this;
            }

            public Builder clearEdition() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.F();
                return this;
            }

            public Builder clearEnumType() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.G();
                return this;
            }

            public Builder clearExtension() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.H();
                return this;
            }

            public Builder clearMessageType() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.I();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.J();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.K();
                return this;
            }

            public Builder clearPackage() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.L();
                return this;
            }

            public Builder clearPublicDependency() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.M();
                return this;
            }

            public Builder clearService() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.N();
                return this;
            }

            public Builder clearSourceCodeInfo() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.O();
                return this;
            }

            public Builder clearSyntax() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.P();
                return this;
            }

            public Builder clearWeakDependency() {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.Q();
                return this;
            }

            public String getDependency(int i) {
                return ((FileDescriptorProto) this.instance).getDependency(i);
            }

            public ByteString getDependencyBytes(int i) {
                return ((FileDescriptorProto) this.instance).getDependencyBytes(i);
            }

            public int getDependencyCount() {
                return ((FileDescriptorProto) this.instance).getDependencyCount();
            }

            public List<String> getDependencyList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getDependencyList());
            }

            public Edition getEdition() {
                return ((FileDescriptorProto) this.instance).getEdition();
            }

            public EnumDescriptorProto getEnumType(int i) {
                return ((FileDescriptorProto) this.instance).getEnumType(i);
            }

            public int getEnumTypeCount() {
                return ((FileDescriptorProto) this.instance).getEnumTypeCount();
            }

            public List<EnumDescriptorProto> getEnumTypeList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getEnumTypeList());
            }

            public FieldDescriptorProto getExtension(int i) {
                return ((FileDescriptorProto) this.instance).getExtension(i);
            }

            public int getExtensionCount() {
                return ((FileDescriptorProto) this.instance).getExtensionCount();
            }

            public List<FieldDescriptorProto> getExtensionList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getExtensionList());
            }

            public DescriptorProto getMessageType(int i) {
                return ((FileDescriptorProto) this.instance).getMessageType(i);
            }

            public int getMessageTypeCount() {
                return ((FileDescriptorProto) this.instance).getMessageTypeCount();
            }

            public List<DescriptorProto> getMessageTypeList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getMessageTypeList());
            }

            public String getName() {
                return ((FileDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((FileDescriptorProto) this.instance).getNameBytes();
            }

            public FileOptions getOptions() {
                return ((FileDescriptorProto) this.instance).getOptions();
            }

            public String getPackage() {
                return ((FileDescriptorProto) this.instance).getPackage();
            }

            public ByteString getPackageBytes() {
                return ((FileDescriptorProto) this.instance).getPackageBytes();
            }

            public int getPublicDependency(int i) {
                return ((FileDescriptorProto) this.instance).getPublicDependency(i);
            }

            public int getPublicDependencyCount() {
                return ((FileDescriptorProto) this.instance).getPublicDependencyCount();
            }

            public List<Integer> getPublicDependencyList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getPublicDependencyList());
            }

            public ServiceDescriptorProto getService(int i) {
                return ((FileDescriptorProto) this.instance).getService(i);
            }

            public int getServiceCount() {
                return ((FileDescriptorProto) this.instance).getServiceCount();
            }

            public List<ServiceDescriptorProto> getServiceList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getServiceList());
            }

            public SourceCodeInfo getSourceCodeInfo() {
                return ((FileDescriptorProto) this.instance).getSourceCodeInfo();
            }

            public String getSyntax() {
                return ((FileDescriptorProto) this.instance).getSyntax();
            }

            public ByteString getSyntaxBytes() {
                return ((FileDescriptorProto) this.instance).getSyntaxBytes();
            }

            public int getWeakDependency(int i) {
                return ((FileDescriptorProto) this.instance).getWeakDependency(i);
            }

            public int getWeakDependencyCount() {
                return ((FileDescriptorProto) this.instance).getWeakDependencyCount();
            }

            public List<Integer> getWeakDependencyList() {
                return Collections.unmodifiableList(((FileDescriptorProto) this.instance).getWeakDependencyList());
            }

            public boolean hasEdition() {
                return ((FileDescriptorProto) this.instance).hasEdition();
            }

            public boolean hasName() {
                return ((FileDescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((FileDescriptorProto) this.instance).hasOptions();
            }

            public boolean hasPackage() {
                return ((FileDescriptorProto) this.instance).hasPackage();
            }

            public boolean hasSourceCodeInfo() {
                return ((FileDescriptorProto) this.instance).hasSourceCodeInfo();
            }

            public boolean hasSyntax() {
                return ((FileDescriptorProto) this.instance).hasSyntax();
            }

            public Builder mergeOptions(FileOptions fileOptions) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.W(fileOptions);
                return this;
            }

            public Builder mergeSourceCodeInfo(SourceCodeInfo sourceCodeInfo) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.X(sourceCodeInfo);
                return this;
            }

            public Builder removeEnumType(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.Y(i);
                return this;
            }

            public Builder removeExtension(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.Z(i);
                return this;
            }

            public Builder removeMessageType(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.a0(i);
                return this;
            }

            public Builder removeService(int i) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.b0(i);
                return this;
            }

            public Builder setDependency(int i, String str) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.c0(i, str);
                return this;
            }

            public Builder setEdition(Edition edition) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.d0(edition);
                return this;
            }

            public Builder setEnumType(int i, EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.e0(i, enumDescriptorProtoBuild);
                return this;
            }

            public Builder setExtension(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.f0(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder setMessageType(int i, DescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.g0(i, descriptorProtoBuild);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.h0(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.i0(byteString);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(FileOptions.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                FileOptions fileOptions = (FileOptions) builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.j0(fileOptions);
                return this;
            }

            public Builder setPackage(String str) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.k0(str);
                return this;
            }

            public Builder setPackageBytes(ByteString byteString) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.l0(byteString);
                return this;
            }

            public Builder setPublicDependency(int i, int i2) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i3 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.m0(i, i2);
                return this;
            }

            public Builder setService(int i, ServiceDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                ServiceDescriptorProto serviceDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.n0(i, serviceDescriptorProtoBuild);
                return this;
            }

            public Builder setSourceCodeInfo(SourceCodeInfo.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                SourceCodeInfo sourceCodeInfoBuild = builder.build();
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.o0(sourceCodeInfoBuild);
                return this;
            }

            public Builder setSyntax(String str) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.p0(str);
                return this;
            }

            public Builder setSyntaxBytes(ByteString byteString) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.q0(byteString);
                return this;
            }

            public Builder setWeakDependency(int i, int i2) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i3 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.r0(i, i2);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addEnumType(int i, EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.u(i, enumDescriptorProto);
                return this;
            }

            public Builder addExtension(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.w(i, fieldDescriptorProto);
                return this;
            }

            public Builder addMessageType(int i, DescriptorProto descriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.y(i, descriptorProto);
                return this;
            }

            public Builder addService(int i, ServiceDescriptorProto serviceDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.B(i, serviceDescriptorProto);
                return this;
            }

            public Builder setEnumType(int i, EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.e0(i, enumDescriptorProto);
                return this;
            }

            public Builder setExtension(int i, FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.f0(i, fieldDescriptorProto);
                return this;
            }

            public Builder setMessageType(int i, DescriptorProto descriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.g0(i, descriptorProto);
                return this;
            }

            public Builder setOptions(FileOptions fileOptions) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.j0(fileOptions);
                return this;
            }

            public Builder setService(int i, ServiceDescriptorProto serviceDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.n0(i, serviceDescriptorProto);
                return this;
            }

            public Builder setSourceCodeInfo(SourceCodeInfo sourceCodeInfo) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.o0(sourceCodeInfo);
                return this;
            }

            public Builder addEnumType(EnumDescriptorProto enumDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.v(enumDescriptorProto);
                return this;
            }

            public Builder addExtension(FieldDescriptorProto fieldDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.x(fieldDescriptorProto);
                return this;
            }

            public Builder addMessageType(DescriptorProto descriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.z(descriptorProto);
                return this;
            }

            public Builder addService(ServiceDescriptorProto serviceDescriptorProto) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                int i = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.C(serviceDescriptorProto);
                return this;
            }

            public Builder addEnumType(int i, EnumDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                EnumDescriptorProto enumDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.u(i, enumDescriptorProtoBuild);
                return this;
            }

            public Builder addExtension(int i, FieldDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                FieldDescriptorProto fieldDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.w(i, fieldDescriptorProtoBuild);
                return this;
            }

            public Builder addMessageType(int i, DescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                DescriptorProto descriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.y(i, descriptorProtoBuild);
                return this;
            }

            public Builder addService(int i, ServiceDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorProto fileDescriptorProto = (FileDescriptorProto) this.instance;
                ServiceDescriptorProto serviceDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorProto.NAME_FIELD_NUMBER;
                fileDescriptorProto.B(i, serviceDescriptorProtoBuild);
                return this;
            }
        }

        public static Builder newBuilder(FileDescriptorProto fileDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(fileDescriptorProto);
        }

        public static FileDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FileDescriptorProto parseFrom(ByteString byteString) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FileDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FileDescriptorProto parseFrom(byte[] bArr) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FileDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FileDescriptorProto parseFrom(InputStream inputStream) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FileDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FileDescriptorSet extends GeneratedMessageLite<FileDescriptorSet, Builder> implements FileDescriptorSetOrBuilder {
        private static final FileDescriptorSet DEFAULT_INSTANCE;
        public static final int FILE_FIELD_NUMBER = 1;
        private static volatile Parser<FileDescriptorSet> PARSER;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<FileDescriptorProto> file_ = GeneratedMessageLite.emptyProtobufList();

        static {
            FileDescriptorSet fileDescriptorSet = new FileDescriptorSet();
            DEFAULT_INSTANCE = fileDescriptorSet;
            GeneratedMessageLite.registerDefaultInstance(FileDescriptorSet.class, fileDescriptorSet);
        }

        private FileDescriptorSet() {
        }

        public static FileDescriptorSet getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static FileDescriptorSet parseDelimitedFrom(InputStream inputStream) {
            return (FileDescriptorSet) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileDescriptorSet parseFrom(ByteBuffer byteBuffer) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FileDescriptorSet> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FileDescriptorSet();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0001\u0000\u0000\u0001\u0001\u0001\u0000\u0001\u0001\u0001Л", new Object[]{"file_", FileDescriptorProto.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FileDescriptorSet> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FileDescriptorSet.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public FileDescriptorProto getFile(int i) {
            return this.file_.get(i);
        }

        public int getFileCount() {
            return this.file_.size();
        }

        public List<FileDescriptorProto> getFileList() {
            return this.file_;
        }

        public FileDescriptorProtoOrBuilder getFileOrBuilder(int i) {
            return this.file_.get(i);
        }

        public List<? extends FileDescriptorProtoOrBuilder> getFileOrBuilderList() {
            return this.file_;
        }

        public final void l(Iterable iterable) {
            p();
            AbstractMessageLite.addAll(iterable, this.file_);
        }

        public final void m(int i, FileDescriptorProto fileDescriptorProto) {
            fileDescriptorProto.getClass();
            p();
            this.file_.add(i, fileDescriptorProto);
        }

        public final void n(FileDescriptorProto fileDescriptorProto) {
            fileDescriptorProto.getClass();
            p();
            this.file_.add(fileDescriptorProto);
        }

        public final void o() {
            this.file_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void p() {
            Internal.ProtobufList<FileDescriptorProto> protobufList = this.file_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.file_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        public final void q(int i) {
            p();
            this.file_.remove(i);
        }

        public final void r(int i, FileDescriptorProto fileDescriptorProto) {
            fileDescriptorProto.getClass();
            p();
            this.file_.set(i, fileDescriptorProto);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<FileDescriptorSet, Builder> implements FileDescriptorSetOrBuilder {
            private Builder() {
                super(FileDescriptorSet.DEFAULT_INSTANCE);
            }

            public Builder addAllFile(Iterable<? extends FileDescriptorProto> iterable) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.l(iterable);
                return this;
            }

            public Builder addFile(FileDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                FileDescriptorProto fileDescriptorProtoBuild = builder.build();
                int i = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.n(fileDescriptorProtoBuild);
                return this;
            }

            public Builder clearFile() {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.o();
                return this;
            }

            public FileDescriptorProto getFile(int i) {
                return ((FileDescriptorSet) this.instance).getFile(i);
            }

            public int getFileCount() {
                return ((FileDescriptorSet) this.instance).getFileCount();
            }

            public List<FileDescriptorProto> getFileList() {
                return Collections.unmodifiableList(((FileDescriptorSet) this.instance).getFileList());
            }

            public Builder removeFile(int i) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i2 = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.q(i);
                return this;
            }

            public Builder setFile(int i, FileDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                FileDescriptorProto fileDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.r(i, fileDescriptorProtoBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addFile(int i, FileDescriptorProto fileDescriptorProto) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i2 = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.m(i, fileDescriptorProto);
                return this;
            }

            public Builder setFile(int i, FileDescriptorProto fileDescriptorProto) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i2 = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.r(i, fileDescriptorProto);
                return this;
            }

            public Builder addFile(FileDescriptorProto fileDescriptorProto) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                int i = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.n(fileDescriptorProto);
                return this;
            }

            public Builder addFile(int i, FileDescriptorProto.Builder builder) {
                copyOnWrite();
                FileDescriptorSet fileDescriptorSet = (FileDescriptorSet) this.instance;
                FileDescriptorProto fileDescriptorProtoBuild = builder.build();
                int i2 = FileDescriptorSet.FILE_FIELD_NUMBER;
                fileDescriptorSet.m(i, fileDescriptorProtoBuild);
                return this;
            }
        }

        public static Builder newBuilder(FileDescriptorSet fileDescriptorSet) {
            return DEFAULT_INSTANCE.createBuilder(fileDescriptorSet);
        }

        public static FileDescriptorSet parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileDescriptorSet parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FileDescriptorSet parseFrom(ByteString byteString) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FileDescriptorSet parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FileDescriptorSet parseFrom(byte[] bArr) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FileDescriptorSet parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FileDescriptorSet parseFrom(InputStream inputStream) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileDescriptorSet parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileDescriptorSet parseFrom(CodedInputStream codedInputStream) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FileDescriptorSet parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileDescriptorSet) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FileOptions extends GeneratedMessageLite.ExtendableMessage<FileOptions, Builder> implements FileOptionsOrBuilder {
        public static final int CC_ENABLE_ARENAS_FIELD_NUMBER = 31;
        public static final int CC_GENERIC_SERVICES_FIELD_NUMBER = 16;
        public static final int CSHARP_NAMESPACE_FIELD_NUMBER = 37;
        private static final FileOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 23;
        public static final int FEATURES_FIELD_NUMBER = 50;
        public static final int GO_PACKAGE_FIELD_NUMBER = 11;
        public static final int JAVA_GENERATE_EQUALS_AND_HASH_FIELD_NUMBER = 20;
        public static final int JAVA_GENERIC_SERVICES_FIELD_NUMBER = 17;
        public static final int JAVA_MULTIPLE_FILES_FIELD_NUMBER = 10;
        public static final int JAVA_OUTER_CLASSNAME_FIELD_NUMBER = 8;
        public static final int JAVA_PACKAGE_FIELD_NUMBER = 1;
        public static final int JAVA_STRING_CHECK_UTF8_FIELD_NUMBER = 27;
        public static final int OBJC_CLASS_PREFIX_FIELD_NUMBER = 36;
        public static final int OPTIMIZE_FOR_FIELD_NUMBER = 9;
        private static volatile Parser<FileOptions> PARSER = null;
        public static final int PHP_CLASS_PREFIX_FIELD_NUMBER = 40;
        public static final int PHP_METADATA_NAMESPACE_FIELD_NUMBER = 44;
        public static final int PHP_NAMESPACE_FIELD_NUMBER = 41;
        public static final int PY_GENERIC_SERVICES_FIELD_NUMBER = 18;
        public static final int RUBY_PACKAGE_FIELD_NUMBER = 45;
        public static final int SWIFT_PREFIX_FIELD_NUMBER = 39;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private boolean ccGenericServices_;
        private boolean deprecated_;
        private FeatureSet features_;
        private boolean javaGenerateEqualsAndHash_;
        private boolean javaGenericServices_;
        private boolean javaMultipleFiles_;
        private boolean javaStringCheckUtf8_;
        private boolean pyGenericServices_;
        private byte memoizedIsInitialized = 2;
        private String javaPackage_ = "";
        private String javaOuterClassname_ = "";
        private int optimizeFor_ = 1;
        private String goPackage_ = "";
        private boolean ccEnableArenas_ = true;
        private String objcClassPrefix_ = "";
        private String csharpNamespace_ = "";
        private String swiftPrefix_ = "";
        private String phpClassPrefix_ = "";
        private String phpNamespace_ = "";
        private String phpMetadataNamespace_ = "";
        private String rubyPackage_ = "";
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            FileOptions fileOptions = new FileOptions();
            DEFAULT_INSTANCE = fileOptions;
            GeneratedMessageLite.registerDefaultInstance(FileOptions.class, fileOptions);
        }

        private FileOptions() {
        }

        public static FileOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static FileOptions parseDelimitedFrom(InputStream inputStream) {
            return (FileOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileOptions parseFrom(ByteBuffer byteBuffer) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<FileOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A() {
            this.bitField0_ &= -3;
            this.javaOuterClassname_ = getDefaultInstance().getJavaOuterClassname();
        }

        public final void B() {
            this.bitField0_ &= -2;
            this.javaPackage_ = getDefaultInstance().getJavaPackage();
        }

        public final void C() {
            this.bitField0_ &= -17;
            this.javaStringCheckUtf8_ = false;
        }

        public final void D() {
            this.bitField0_ &= -4097;
            this.objcClassPrefix_ = getDefaultInstance().getObjcClassPrefix();
        }

        public final void E() {
            this.bitField0_ &= -33;
            this.optimizeFor_ = 1;
        }

        public final void F() {
            this.bitField0_ &= -32769;
            this.phpClassPrefix_ = getDefaultInstance().getPhpClassPrefix();
        }

        public final void G() {
            this.bitField0_ &= -131073;
            this.phpMetadataNamespace_ = getDefaultInstance().getPhpMetadataNamespace();
        }

        public final void H() {
            this.bitField0_ &= -65537;
            this.phpNamespace_ = getDefaultInstance().getPhpNamespace();
        }

        public final void I() {
            this.bitField0_ &= -513;
            this.pyGenericServices_ = false;
        }

        public final void J() {
            this.bitField0_ &= -262145;
            this.rubyPackage_ = getDefaultInstance().getRubyPackage();
        }

        public final void K() {
            this.bitField0_ &= -16385;
            this.swiftPrefix_ = getDefaultInstance().getSwiftPrefix();
        }

        public final void L() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void M() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void N(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_COLLAPSE;
        }

        public final void O(int i) {
            M();
            this.uninterpretedOption_.remove(i);
        }

        public final void P(boolean z) {
            this.bitField0_ |= 2048;
            this.ccEnableArenas_ = z;
        }

        public final void Q(boolean z) {
            this.bitField0_ |= 128;
            this.ccGenericServices_ = z;
        }

        public final void R(String str) {
            str.getClass();
            this.bitField0_ |= 8192;
            this.csharpNamespace_ = str;
        }

        public final void S(ByteString byteString) {
            this.csharpNamespace_ = byteString.toStringUtf8();
            this.bitField0_ |= 8192;
        }

        public final void T(boolean z) {
            this.bitField0_ |= 1024;
            this.deprecated_ = z;
        }

        public final void U(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_COLLAPSE;
        }

        public final void V(String str) {
            str.getClass();
            this.bitField0_ |= 64;
            this.goPackage_ = str;
        }

        public final void W(ByteString byteString) {
            this.goPackage_ = byteString.toStringUtf8();
            this.bitField0_ |= 64;
        }

        public final void X(boolean z) {
            this.bitField0_ |= 8;
            this.javaGenerateEqualsAndHash_ = z;
        }

        public final void Y(boolean z) {
            this.bitField0_ |= 256;
            this.javaGenericServices_ = z;
        }

        public final void Z(boolean z) {
            this.bitField0_ |= 4;
            this.javaMultipleFiles_ = z;
        }

        public final void a0(String str) {
            str.getClass();
            this.bitField0_ |= 2;
            this.javaOuterClassname_ = str;
        }

        public final void b0(ByteString byteString) {
            this.javaOuterClassname_ = byteString.toStringUtf8();
            this.bitField0_ |= 2;
        }

        public final void c0(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.javaPackage_ = str;
        }

        public final void d0(ByteString byteString) {
            this.javaPackage_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new FileOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0015\u0000\u0001\u0001ϧ\u0015\u0000\u0001\u0002\u0001ဈ\u0000\bဈ\u0001\t᠌\u0005\nဇ\u0002\u000bဈ\u0006\u0010ဇ\u0007\u0011ဇ\b\u0012ဇ\t\u0014ဇ\u0003\u0017ဇ\n\u001bဇ\u0004\u001fဇ\u000b$ဈ\f%ဈ\r'ဈ\u000e(ဈ\u000f)ဈ\u0010,ဈ\u0011-ဈ\u00122ᐉ\u0013ϧЛ", new Object[]{"bitField0_", "javaPackage_", "javaOuterClassname_", "optimizeFor_", OptimizeMode.internalGetVerifier(), "javaMultipleFiles_", "goPackage_", "ccGenericServices_", "javaGenericServices_", "pyGenericServices_", "javaGenerateEqualsAndHash_", "deprecated_", "javaStringCheckUtf8_", "ccEnableArenas_", "objcClassPrefix_", "csharpNamespace_", "swiftPrefix_", "phpClassPrefix_", "phpNamespace_", "phpMetadataNamespace_", "rubyPackage_", "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<FileOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (FileOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public final void e0(boolean z) {
            this.bitField0_ |= 16;
            this.javaStringCheckUtf8_ = z;
        }

        public final void f0(String str) {
            str.getClass();
            this.bitField0_ |= 4096;
            this.objcClassPrefix_ = str;
        }

        public final void g0(ByteString byteString) {
            this.objcClassPrefix_ = byteString.toStringUtf8();
            this.bitField0_ |= 4096;
        }

        public boolean getCcEnableArenas() {
            return this.ccEnableArenas_;
        }

        public boolean getCcGenericServices() {
            return this.ccGenericServices_;
        }

        public String getCsharpNamespace() {
            return this.csharpNamespace_;
        }

        public ByteString getCsharpNamespaceBytes() {
            return ByteString.copyFromUtf8(this.csharpNamespace_);
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public String getGoPackage() {
            return this.goPackage_;
        }

        public ByteString getGoPackageBytes() {
            return ByteString.copyFromUtf8(this.goPackage_);
        }

        @Deprecated
        public boolean getJavaGenerateEqualsAndHash() {
            return this.javaGenerateEqualsAndHash_;
        }

        public boolean getJavaGenericServices() {
            return this.javaGenericServices_;
        }

        public boolean getJavaMultipleFiles() {
            return this.javaMultipleFiles_;
        }

        public String getJavaOuterClassname() {
            return this.javaOuterClassname_;
        }

        public ByteString getJavaOuterClassnameBytes() {
            return ByteString.copyFromUtf8(this.javaOuterClassname_);
        }

        public String getJavaPackage() {
            return this.javaPackage_;
        }

        public ByteString getJavaPackageBytes() {
            return ByteString.copyFromUtf8(this.javaPackage_);
        }

        public boolean getJavaStringCheckUtf8() {
            return this.javaStringCheckUtf8_;
        }

        public String getObjcClassPrefix() {
            return this.objcClassPrefix_;
        }

        public ByteString getObjcClassPrefixBytes() {
            return ByteString.copyFromUtf8(this.objcClassPrefix_);
        }

        public OptimizeMode getOptimizeFor() {
            OptimizeMode optimizeModeForNumber = OptimizeMode.forNumber(this.optimizeFor_);
            return optimizeModeForNumber == null ? OptimizeMode.SPEED : optimizeModeForNumber;
        }

        public String getPhpClassPrefix() {
            return this.phpClassPrefix_;
        }

        public ByteString getPhpClassPrefixBytes() {
            return ByteString.copyFromUtf8(this.phpClassPrefix_);
        }

        public String getPhpMetadataNamespace() {
            return this.phpMetadataNamespace_;
        }

        public ByteString getPhpMetadataNamespaceBytes() {
            return ByteString.copyFromUtf8(this.phpMetadataNamespace_);
        }

        public String getPhpNamespace() {
            return this.phpNamespace_;
        }

        public ByteString getPhpNamespaceBytes() {
            return ByteString.copyFromUtf8(this.phpNamespace_);
        }

        public boolean getPyGenericServices() {
            return this.pyGenericServices_;
        }

        public String getRubyPackage() {
            return this.rubyPackage_;
        }

        public ByteString getRubyPackageBytes() {
            return ByteString.copyFromUtf8(this.rubyPackage_);
        }

        public String getSwiftPrefix() {
            return this.swiftPrefix_;
        }

        public ByteString getSwiftPrefixBytes() {
            return ByteString.copyFromUtf8(this.swiftPrefix_);
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public final void h0(OptimizeMode optimizeMode) {
            this.optimizeFor_ = optimizeMode.getNumber();
            this.bitField0_ |= 32;
        }

        public boolean hasCcEnableArenas() {
            return (this.bitField0_ & 2048) != 0;
        }

        public boolean hasCcGenericServices() {
            return (this.bitField0_ & 128) != 0;
        }

        public boolean hasCsharpNamespace() {
            return (this.bitField0_ & 8192) != 0;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 1024) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & AccessibilityNodeInfoCompat.ACTION_COLLAPSE) != 0;
        }

        public boolean hasGoPackage() {
            return (this.bitField0_ & 64) != 0;
        }

        @Deprecated
        public boolean hasJavaGenerateEqualsAndHash() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasJavaGenericServices() {
            return (this.bitField0_ & 256) != 0;
        }

        public boolean hasJavaMultipleFiles() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasJavaOuterClassname() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasJavaPackage() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasJavaStringCheckUtf8() {
            return (this.bitField0_ & 16) != 0;
        }

        public boolean hasObjcClassPrefix() {
            return (this.bitField0_ & 4096) != 0;
        }

        public boolean hasOptimizeFor() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasPhpClassPrefix() {
            return (this.bitField0_ & AccessibilityNodeInfoCompat.ACTION_PASTE) != 0;
        }

        public boolean hasPhpMetadataNamespace() {
            return (this.bitField0_ & 131072) != 0;
        }

        public boolean hasPhpNamespace() {
            return (this.bitField0_ & 65536) != 0;
        }

        public boolean hasPyGenericServices() {
            return (this.bitField0_ & 512) != 0;
        }

        public boolean hasRubyPackage() {
            return (this.bitField0_ & 262144) != 0;
        }

        public boolean hasSwiftPrefix() {
            return (this.bitField0_ & AccessibilityNodeInfoCompat.ACTION_COPY) != 0;
        }

        public final void i0(String str) {
            str.getClass();
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_PASTE;
            this.phpClassPrefix_ = str;
        }

        public final void j0(ByteString byteString) {
            this.phpClassPrefix_ = byteString.toStringUtf8();
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_PASTE;
        }

        public final void k0(String str) {
            str.getClass();
            this.bitField0_ |= 131072;
            this.phpMetadataNamespace_ = str;
        }

        public final void l0(ByteString byteString) {
            this.phpMetadataNamespace_ = byteString.toStringUtf8();
            this.bitField0_ |= 131072;
        }

        public final void m0(String str) {
            str.getClass();
            this.bitField0_ |= 65536;
            this.phpNamespace_ = str;
        }

        public final void n0(ByteString byteString) {
            this.phpNamespace_ = byteString.toStringUtf8();
            this.bitField0_ |= 65536;
        }

        public final void o(Iterable iterable) {
            M();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void o0(boolean z) {
            this.bitField0_ |= 512;
            this.pyGenericServices_ = z;
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            M();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void p0(String str) {
            str.getClass();
            this.bitField0_ |= 262144;
            this.rubyPackage_ = str;
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            M();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void q0(ByteString byteString) {
            this.rubyPackage_ = byteString.toStringUtf8();
            this.bitField0_ |= 262144;
        }

        public final void r() {
            this.bitField0_ &= -2049;
            this.ccEnableArenas_ = true;
        }

        public final void r0(String str) {
            str.getClass();
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_COPY;
            this.swiftPrefix_ = str;
        }

        public final void s() {
            this.bitField0_ &= -129;
            this.ccGenericServices_ = false;
        }

        public final void s0(ByteString byteString) {
            this.swiftPrefix_ = byteString.toStringUtf8();
            this.bitField0_ |= AccessibilityNodeInfoCompat.ACTION_COPY;
        }

        public final void t() {
            this.bitField0_ &= -8193;
            this.csharpNamespace_ = getDefaultInstance().getCsharpNamespace();
        }

        public final void t0(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            M();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        public final void u() {
            this.bitField0_ &= -1025;
            this.deprecated_ = false;
        }

        public final void v() {
            this.features_ = null;
            this.bitField0_ &= -524289;
        }

        public final void w() {
            this.bitField0_ &= -65;
            this.goPackage_ = getDefaultInstance().getGoPackage();
        }

        public final void x() {
            this.bitField0_ &= -9;
            this.javaGenerateEqualsAndHash_ = false;
        }

        public final void y() {
            this.bitField0_ &= -257;
            this.javaGenericServices_ = false;
        }

        public final void z() {
            this.bitField0_ &= -5;
            this.javaMultipleFiles_ = false;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<FileOptions, Builder> implements FileOptionsOrBuilder {
            private Builder() {
                super(FileOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearCcEnableArenas() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.r();
                return this;
            }

            public Builder clearCcGenericServices() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.s();
                return this;
            }

            public Builder clearCsharpNamespace() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.t();
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.u();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.v();
                return this;
            }

            public Builder clearGoPackage() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.w();
                return this;
            }

            @Deprecated
            public Builder clearJavaGenerateEqualsAndHash() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.x();
                return this;
            }

            public Builder clearJavaGenericServices() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.y();
                return this;
            }

            public Builder clearJavaMultipleFiles() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.z();
                return this;
            }

            public Builder clearJavaOuterClassname() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.A();
                return this;
            }

            public Builder clearJavaPackage() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.B();
                return this;
            }

            public Builder clearJavaStringCheckUtf8() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.C();
                return this;
            }

            public Builder clearObjcClassPrefix() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.D();
                return this;
            }

            public Builder clearOptimizeFor() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.E();
                return this;
            }

            public Builder clearPhpClassPrefix() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.F();
                return this;
            }

            public Builder clearPhpMetadataNamespace() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.G();
                return this;
            }

            public Builder clearPhpNamespace() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.H();
                return this;
            }

            public Builder clearPyGenericServices() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.I();
                return this;
            }

            public Builder clearRubyPackage() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.J();
                return this;
            }

            public Builder clearSwiftPrefix() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.K();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.L();
                return this;
            }

            public boolean getCcEnableArenas() {
                return ((FileOptions) this.instance).getCcEnableArenas();
            }

            public boolean getCcGenericServices() {
                return ((FileOptions) this.instance).getCcGenericServices();
            }

            public String getCsharpNamespace() {
                return ((FileOptions) this.instance).getCsharpNamespace();
            }

            public ByteString getCsharpNamespaceBytes() {
                return ((FileOptions) this.instance).getCsharpNamespaceBytes();
            }

            public boolean getDeprecated() {
                return ((FileOptions) this.instance).getDeprecated();
            }

            public FeatureSet getFeatures() {
                return ((FileOptions) this.instance).getFeatures();
            }

            public String getGoPackage() {
                return ((FileOptions) this.instance).getGoPackage();
            }

            public ByteString getGoPackageBytes() {
                return ((FileOptions) this.instance).getGoPackageBytes();
            }

            @Deprecated
            public boolean getJavaGenerateEqualsAndHash() {
                return ((FileOptions) this.instance).getJavaGenerateEqualsAndHash();
            }

            public boolean getJavaGenericServices() {
                return ((FileOptions) this.instance).getJavaGenericServices();
            }

            public boolean getJavaMultipleFiles() {
                return ((FileOptions) this.instance).getJavaMultipleFiles();
            }

            public String getJavaOuterClassname() {
                return ((FileOptions) this.instance).getJavaOuterClassname();
            }

            public ByteString getJavaOuterClassnameBytes() {
                return ((FileOptions) this.instance).getJavaOuterClassnameBytes();
            }

            public String getJavaPackage() {
                return ((FileOptions) this.instance).getJavaPackage();
            }

            public ByteString getJavaPackageBytes() {
                return ((FileOptions) this.instance).getJavaPackageBytes();
            }

            public boolean getJavaStringCheckUtf8() {
                return ((FileOptions) this.instance).getJavaStringCheckUtf8();
            }

            public String getObjcClassPrefix() {
                return ((FileOptions) this.instance).getObjcClassPrefix();
            }

            public ByteString getObjcClassPrefixBytes() {
                return ((FileOptions) this.instance).getObjcClassPrefixBytes();
            }

            public OptimizeMode getOptimizeFor() {
                return ((FileOptions) this.instance).getOptimizeFor();
            }

            public String getPhpClassPrefix() {
                return ((FileOptions) this.instance).getPhpClassPrefix();
            }

            public ByteString getPhpClassPrefixBytes() {
                return ((FileOptions) this.instance).getPhpClassPrefixBytes();
            }

            public String getPhpMetadataNamespace() {
                return ((FileOptions) this.instance).getPhpMetadataNamespace();
            }

            public ByteString getPhpMetadataNamespaceBytes() {
                return ((FileOptions) this.instance).getPhpMetadataNamespaceBytes();
            }

            public String getPhpNamespace() {
                return ((FileOptions) this.instance).getPhpNamespace();
            }

            public ByteString getPhpNamespaceBytes() {
                return ((FileOptions) this.instance).getPhpNamespaceBytes();
            }

            public boolean getPyGenericServices() {
                return ((FileOptions) this.instance).getPyGenericServices();
            }

            public String getRubyPackage() {
                return ((FileOptions) this.instance).getRubyPackage();
            }

            public ByteString getRubyPackageBytes() {
                return ((FileOptions) this.instance).getRubyPackageBytes();
            }

            public String getSwiftPrefix() {
                return ((FileOptions) this.instance).getSwiftPrefix();
            }

            public ByteString getSwiftPrefixBytes() {
                return ((FileOptions) this.instance).getSwiftPrefixBytes();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((FileOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((FileOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((FileOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasCcEnableArenas() {
                return ((FileOptions) this.instance).hasCcEnableArenas();
            }

            public boolean hasCcGenericServices() {
                return ((FileOptions) this.instance).hasCcGenericServices();
            }

            public boolean hasCsharpNamespace() {
                return ((FileOptions) this.instance).hasCsharpNamespace();
            }

            public boolean hasDeprecated() {
                return ((FileOptions) this.instance).hasDeprecated();
            }

            public boolean hasFeatures() {
                return ((FileOptions) this.instance).hasFeatures();
            }

            public boolean hasGoPackage() {
                return ((FileOptions) this.instance).hasGoPackage();
            }

            @Deprecated
            public boolean hasJavaGenerateEqualsAndHash() {
                return ((FileOptions) this.instance).hasJavaGenerateEqualsAndHash();
            }

            public boolean hasJavaGenericServices() {
                return ((FileOptions) this.instance).hasJavaGenericServices();
            }

            public boolean hasJavaMultipleFiles() {
                return ((FileOptions) this.instance).hasJavaMultipleFiles();
            }

            public boolean hasJavaOuterClassname() {
                return ((FileOptions) this.instance).hasJavaOuterClassname();
            }

            public boolean hasJavaPackage() {
                return ((FileOptions) this.instance).hasJavaPackage();
            }

            public boolean hasJavaStringCheckUtf8() {
                return ((FileOptions) this.instance).hasJavaStringCheckUtf8();
            }

            public boolean hasObjcClassPrefix() {
                return ((FileOptions) this.instance).hasObjcClassPrefix();
            }

            public boolean hasOptimizeFor() {
                return ((FileOptions) this.instance).hasOptimizeFor();
            }

            public boolean hasPhpClassPrefix() {
                return ((FileOptions) this.instance).hasPhpClassPrefix();
            }

            public boolean hasPhpMetadataNamespace() {
                return ((FileOptions) this.instance).hasPhpMetadataNamespace();
            }

            public boolean hasPhpNamespace() {
                return ((FileOptions) this.instance).hasPhpNamespace();
            }

            public boolean hasPyGenericServices() {
                return ((FileOptions) this.instance).hasPyGenericServices();
            }

            public boolean hasRubyPackage() {
                return ((FileOptions) this.instance).hasRubyPackage();
            }

            public boolean hasSwiftPrefix() {
                return ((FileOptions) this.instance).hasSwiftPrefix();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.N(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i2 = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.O(i);
                return this;
            }

            public Builder setCcEnableArenas(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.P(z);
                return this;
            }

            public Builder setCcGenericServices(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.Q(z);
                return this;
            }

            public Builder setCsharpNamespace(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.R(str);
                return this;
            }

            public Builder setCsharpNamespaceBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.S(byteString);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.T(z);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.U(featureSet);
                return this;
            }

            public Builder setGoPackage(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.V(str);
                return this;
            }

            public Builder setGoPackageBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.W(byteString);
                return this;
            }

            @Deprecated
            public Builder setJavaGenerateEqualsAndHash(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.X(z);
                return this;
            }

            public Builder setJavaGenericServices(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.Y(z);
                return this;
            }

            public Builder setJavaMultipleFiles(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.Z(z);
                return this;
            }

            public Builder setJavaOuterClassname(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.a0(str);
                return this;
            }

            public Builder setJavaOuterClassnameBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.b0(byteString);
                return this;
            }

            public Builder setJavaPackage(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.c0(str);
                return this;
            }

            public Builder setJavaPackageBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.d0(byteString);
                return this;
            }

            public Builder setJavaStringCheckUtf8(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.e0(z);
                return this;
            }

            public Builder setObjcClassPrefix(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.f0(str);
                return this;
            }

            public Builder setObjcClassPrefixBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.g0(byteString);
                return this;
            }

            public Builder setOptimizeFor(OptimizeMode optimizeMode) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.h0(optimizeMode);
                return this;
            }

            public Builder setPhpClassPrefix(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.i0(str);
                return this;
            }

            public Builder setPhpClassPrefixBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.j0(byteString);
                return this;
            }

            public Builder setPhpMetadataNamespace(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.k0(str);
                return this;
            }

            public Builder setPhpMetadataNamespaceBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.l0(byteString);
                return this;
            }

            public Builder setPhpNamespace(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.m0(str);
                return this;
            }

            public Builder setPhpNamespaceBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.n0(byteString);
                return this;
            }

            public Builder setPyGenericServices(boolean z) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.o0(z);
                return this;
            }

            public Builder setRubyPackage(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.p0(str);
                return this;
            }

            public Builder setRubyPackageBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.q0(byteString);
                return this;
            }

            public Builder setSwiftPrefix(String str) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.r0(str);
                return this;
            }

            public Builder setSwiftPrefixBytes(ByteString byteString) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.s0(byteString);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.t0(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i2 = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.U(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i2 = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.t0(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                int i = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                FileOptions fileOptions = (FileOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = FileOptions.JAVA_PACKAGE_FIELD_NUMBER;
                fileOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum OptimizeMode implements Internal.EnumLite {
            SPEED(1),
            CODE_SIZE(2),
            LITE_RUNTIME(3);

            public static final int CODE_SIZE_VALUE = 2;
            public static final int LITE_RUNTIME_VALUE = 3;
            public static final int SPEED_VALUE = 1;
            public static final d1 b = new d1();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            OptimizeMode(int i) {
                this.a = i;
            }

            public static OptimizeMode forNumber(int i) {
                if (i == 1) {
                    return SPEED;
                }
                if (i == 2) {
                    return CODE_SIZE;
                }
                if (i != 3) {
                    return null;
                }
                return LITE_RUNTIME;
            }

            public static Internal.EnumLiteMap<OptimizeMode> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return e1.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static OptimizeMode valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(FileOptions fileOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(fileOptions);
        }

        public static FileOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static FileOptions parseFrom(ByteString byteString) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static FileOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static FileOptions parseFrom(byte[] bArr) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static FileOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static FileOptions parseFrom(InputStream inputStream) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static FileOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static FileOptions parseFrom(CodedInputStream codedInputStream) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static FileOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (FileOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class MessageOptions extends GeneratedMessageLite.ExtendableMessage<MessageOptions, Builder> implements MessageOptionsOrBuilder {
        private static final MessageOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 3;
        public static final int DEPRECATED_LEGACY_JSON_FIELD_CONFLICTS_FIELD_NUMBER = 11;
        public static final int FEATURES_FIELD_NUMBER = 12;
        public static final int MAP_ENTRY_FIELD_NUMBER = 7;
        public static final int MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER = 1;
        public static final int NO_STANDARD_DESCRIPTOR_ACCESSOR_FIELD_NUMBER = 2;
        private static volatile Parser<MessageOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private boolean deprecatedLegacyJsonFieldConflicts_;
        private boolean deprecated_;
        private FeatureSet features_;
        private boolean mapEntry_;
        private boolean messageSetWireFormat_;
        private boolean noStandardDescriptorAccessor_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            MessageOptions messageOptions = new MessageOptions();
            DEFAULT_INSTANCE = messageOptions;
            GeneratedMessageLite.registerDefaultInstance(MessageOptions.class, messageOptions);
        }

        private MessageOptions() {
        }

        public static MessageOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static MessageOptions parseDelimitedFrom(InputStream inputStream) {
            return (MessageOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MessageOptions parseFrom(ByteBuffer byteBuffer) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<MessageOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(int i) {
            y();
            this.uninterpretedOption_.remove(i);
        }

        public final void B(boolean z) {
            this.bitField0_ |= 4;
            this.deprecated_ = z;
        }

        public final void C(boolean z) {
            this.bitField0_ |= 16;
            this.deprecatedLegacyJsonFieldConflicts_ = z;
        }

        public final void D(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 32;
        }

        public final void E(boolean z) {
            this.bitField0_ |= 8;
            this.mapEntry_ = z;
        }

        public final void F(boolean z) {
            this.bitField0_ |= 1;
            this.messageSetWireFormat_ = z;
        }

        public final void G(boolean z) {
            this.bitField0_ |= 2;
            this.noStandardDescriptorAccessor_ = z;
        }

        public final void H(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            y();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new MessageOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0007\u0000\u0001\u0001ϧ\u0007\u0000\u0001\u0002\u0001ဇ\u0000\u0002ဇ\u0001\u0003ဇ\u0002\u0007ဇ\u0003\u000bဇ\u0004\fᐉ\u0005ϧЛ", new Object[]{"bitField0_", "messageSetWireFormat_", "noStandardDescriptorAccessor_", "deprecated_", "mapEntry_", "deprecatedLegacyJsonFieldConflicts_", "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<MessageOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (MessageOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        @Deprecated
        public boolean getDeprecatedLegacyJsonFieldConflicts() {
            return this.deprecatedLegacyJsonFieldConflicts_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public boolean getMapEntry() {
            return this.mapEntry_;
        }

        public boolean getMessageSetWireFormat() {
            return this.messageSetWireFormat_;
        }

        public boolean getNoStandardDescriptorAccessor() {
            return this.noStandardDescriptorAccessor_;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 4) != 0;
        }

        @Deprecated
        public boolean hasDeprecatedLegacyJsonFieldConflicts() {
            return (this.bitField0_ & 16) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 32) != 0;
        }

        public boolean hasMapEntry() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasMessageSetWireFormat() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasNoStandardDescriptorAccessor() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void o(Iterable iterable) {
            y();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            y();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            y();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.bitField0_ &= -5;
            this.deprecated_ = false;
        }

        public final void s() {
            this.bitField0_ &= -17;
            this.deprecatedLegacyJsonFieldConflicts_ = false;
        }

        public final void t() {
            this.features_ = null;
            this.bitField0_ &= -33;
        }

        public final void u() {
            this.bitField0_ &= -9;
            this.mapEntry_ = false;
        }

        public final void v() {
            this.bitField0_ &= -2;
            this.messageSetWireFormat_ = false;
        }

        public final void w() {
            this.bitField0_ &= -3;
            this.noStandardDescriptorAccessor_ = false;
        }

        public final void x() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void y() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void z(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 32;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<MessageOptions, Builder> implements MessageOptionsOrBuilder {
            private Builder() {
                super(MessageOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.r();
                return this;
            }

            @Deprecated
            public Builder clearDeprecatedLegacyJsonFieldConflicts() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.s();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.t();
                return this;
            }

            public Builder clearMapEntry() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.u();
                return this;
            }

            public Builder clearMessageSetWireFormat() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.v();
                return this;
            }

            public Builder clearNoStandardDescriptorAccessor() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.w();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.x();
                return this;
            }

            public boolean getDeprecated() {
                return ((MessageOptions) this.instance).getDeprecated();
            }

            @Deprecated
            public boolean getDeprecatedLegacyJsonFieldConflicts() {
                return ((MessageOptions) this.instance).getDeprecatedLegacyJsonFieldConflicts();
            }

            public FeatureSet getFeatures() {
                return ((MessageOptions) this.instance).getFeatures();
            }

            public boolean getMapEntry() {
                return ((MessageOptions) this.instance).getMapEntry();
            }

            public boolean getMessageSetWireFormat() {
                return ((MessageOptions) this.instance).getMessageSetWireFormat();
            }

            public boolean getNoStandardDescriptorAccessor() {
                return ((MessageOptions) this.instance).getNoStandardDescriptorAccessor();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((MessageOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((MessageOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((MessageOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasDeprecated() {
                return ((MessageOptions) this.instance).hasDeprecated();
            }

            @Deprecated
            public boolean hasDeprecatedLegacyJsonFieldConflicts() {
                return ((MessageOptions) this.instance).hasDeprecatedLegacyJsonFieldConflicts();
            }

            public boolean hasFeatures() {
                return ((MessageOptions) this.instance).hasFeatures();
            }

            public boolean hasMapEntry() {
                return ((MessageOptions) this.instance).hasMapEntry();
            }

            public boolean hasMessageSetWireFormat() {
                return ((MessageOptions) this.instance).hasMessageSetWireFormat();
            }

            public boolean hasNoStandardDescriptorAccessor() {
                return ((MessageOptions) this.instance).hasNoStandardDescriptorAccessor();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.z(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i2 = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.A(i);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.B(z);
                return this;
            }

            @Deprecated
            public Builder setDeprecatedLegacyJsonFieldConflicts(boolean z) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.C(z);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.D(featureSet);
                return this;
            }

            public Builder setMapEntry(boolean z) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.E(z);
                return this;
            }

            public Builder setMessageSetWireFormat(boolean z) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.F(z);
                return this;
            }

            public Builder setNoStandardDescriptorAccessor(boolean z) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.G(z);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.H(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i2 = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.D(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i2 = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.H(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                int i = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                MessageOptions messageOptions = (MessageOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = MessageOptions.MESSAGE_SET_WIRE_FORMAT_FIELD_NUMBER;
                messageOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(MessageOptions messageOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(messageOptions);
        }

        public static MessageOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MessageOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static MessageOptions parseFrom(ByteString byteString) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static MessageOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static MessageOptions parseFrom(byte[] bArr) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static MessageOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static MessageOptions parseFrom(InputStream inputStream) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MessageOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MessageOptions parseFrom(CodedInputStream codedInputStream) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static MessageOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MessageOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class MethodDescriptorProto extends GeneratedMessageLite<MethodDescriptorProto, Builder> implements MethodDescriptorProtoOrBuilder {
        public static final int CLIENT_STREAMING_FIELD_NUMBER = 5;
        private static final MethodDescriptorProto DEFAULT_INSTANCE;
        public static final int INPUT_TYPE_FIELD_NUMBER = 2;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int OPTIONS_FIELD_NUMBER = 4;
        public static final int OUTPUT_TYPE_FIELD_NUMBER = 3;
        private static volatile Parser<MethodDescriptorProto> PARSER = null;
        public static final int SERVER_STREAMING_FIELD_NUMBER = 6;
        private int bitField0_;
        private boolean clientStreaming_;
        private MethodOptions options_;
        private boolean serverStreaming_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private String inputType_ = "";
        private String outputType_ = "";

        static {
            MethodDescriptorProto methodDescriptorProto = new MethodDescriptorProto();
            DEFAULT_INSTANCE = methodDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(MethodDescriptorProto.class, methodDescriptorProto);
        }

        private MethodDescriptorProto() {
        }

        public static MethodDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static MethodDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MethodDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<MethodDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(boolean z) {
            this.bitField0_ |= 32;
            this.serverStreaming_ = z;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new MethodDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0006\u0000\u0001\u0001\u0006\u0006\u0000\u0000\u0001\u0001ဈ\u0000\u0002ဈ\u0001\u0003ဈ\u0002\u0004ᐉ\u0003\u0005ဇ\u0004\u0006ဇ\u0005", new Object[]{"bitField0_", "name_", "inputType_", "outputType_", "options_", "clientStreaming_", "serverStreaming_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<MethodDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (MethodDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getClientStreaming() {
            return this.clientStreaming_;
        }

        public String getInputType() {
            return this.inputType_;
        }

        public ByteString getInputTypeBytes() {
            return ByteString.copyFromUtf8(this.inputType_);
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public MethodOptions getOptions() {
            MethodOptions methodOptions = this.options_;
            return methodOptions == null ? MethodOptions.getDefaultInstance() : methodOptions;
        }

        public String getOutputType() {
            return this.outputType_;
        }

        public ByteString getOutputTypeBytes() {
            return ByteString.copyFromUtf8(this.outputType_);
        }

        public boolean getServerStreaming() {
            return this.serverStreaming_;
        }

        public boolean hasClientStreaming() {
            return (this.bitField0_ & 16) != 0;
        }

        public boolean hasInputType() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 8) != 0;
        }

        public boolean hasOutputType() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasServerStreaming() {
            return (this.bitField0_ & 32) != 0;
        }

        public final void l() {
            this.bitField0_ &= -17;
            this.clientStreaming_ = false;
        }

        public final void m() {
            this.bitField0_ &= -3;
            this.inputType_ = getDefaultInstance().getInputType();
        }

        public final void n() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void o() {
            this.options_ = null;
            this.bitField0_ &= -9;
        }

        public final void p() {
            this.bitField0_ &= -5;
            this.outputType_ = getDefaultInstance().getOutputType();
        }

        public final void q() {
            this.bitField0_ &= -33;
            this.serverStreaming_ = false;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void r(MethodOptions methodOptions) {
            methodOptions.getClass();
            MethodOptions methodOptions2 = this.options_;
            if (methodOptions2 == null || methodOptions2 == MethodOptions.getDefaultInstance()) {
                this.options_ = methodOptions;
            } else {
                this.options_ = ((MethodOptions.Builder) MethodOptions.newBuilder(this.options_).mergeFrom(methodOptions)).buildPartial();
            }
            this.bitField0_ |= 8;
        }

        public final void s(boolean z) {
            this.bitField0_ |= 16;
            this.clientStreaming_ = z;
        }

        public final void t(String str) {
            str.getClass();
            this.bitField0_ |= 2;
            this.inputType_ = str;
        }

        public final void u(ByteString byteString) {
            this.inputType_ = byteString.toStringUtf8();
            this.bitField0_ |= 2;
        }

        public final void v(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void w(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void x(MethodOptions methodOptions) {
            methodOptions.getClass();
            this.options_ = methodOptions;
            this.bitField0_ |= 8;
        }

        public final void y(String str) {
            str.getClass();
            this.bitField0_ |= 4;
            this.outputType_ = str;
        }

        public final void z(ByteString byteString) {
            this.outputType_ = byteString.toStringUtf8();
            this.bitField0_ |= 4;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<MethodDescriptorProto, Builder> implements MethodDescriptorProtoOrBuilder {
            private Builder() {
                super(MethodDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder clearClientStreaming() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.l();
                return this;
            }

            public Builder clearInputType() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.m();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.n();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.o();
                return this;
            }

            public Builder clearOutputType() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.p();
                return this;
            }

            public Builder clearServerStreaming() {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.q();
                return this;
            }

            public boolean getClientStreaming() {
                return ((MethodDescriptorProto) this.instance).getClientStreaming();
            }

            public String getInputType() {
                return ((MethodDescriptorProto) this.instance).getInputType();
            }

            public ByteString getInputTypeBytes() {
                return ((MethodDescriptorProto) this.instance).getInputTypeBytes();
            }

            public String getName() {
                return ((MethodDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((MethodDescriptorProto) this.instance).getNameBytes();
            }

            public MethodOptions getOptions() {
                return ((MethodDescriptorProto) this.instance).getOptions();
            }

            public String getOutputType() {
                return ((MethodDescriptorProto) this.instance).getOutputType();
            }

            public ByteString getOutputTypeBytes() {
                return ((MethodDescriptorProto) this.instance).getOutputTypeBytes();
            }

            public boolean getServerStreaming() {
                return ((MethodDescriptorProto) this.instance).getServerStreaming();
            }

            public boolean hasClientStreaming() {
                return ((MethodDescriptorProto) this.instance).hasClientStreaming();
            }

            public boolean hasInputType() {
                return ((MethodDescriptorProto) this.instance).hasInputType();
            }

            public boolean hasName() {
                return ((MethodDescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((MethodDescriptorProto) this.instance).hasOptions();
            }

            public boolean hasOutputType() {
                return ((MethodDescriptorProto) this.instance).hasOutputType();
            }

            public boolean hasServerStreaming() {
                return ((MethodDescriptorProto) this.instance).hasServerStreaming();
            }

            public Builder mergeOptions(MethodOptions methodOptions) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.r(methodOptions);
                return this;
            }

            public Builder setClientStreaming(boolean z) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.s(z);
                return this;
            }

            public Builder setInputType(String str) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.t(str);
                return this;
            }

            public Builder setInputTypeBytes(ByteString byteString) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.u(byteString);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.v(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.w(byteString);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(MethodOptions.Builder builder) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                MethodOptions methodOptions = (MethodOptions) builder.build();
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.x(methodOptions);
                return this;
            }

            public Builder setOutputType(String str) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.y(str);
                return this;
            }

            public Builder setOutputTypeBytes(ByteString byteString) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.z(byteString);
                return this;
            }

            public Builder setServerStreaming(boolean z) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.A(z);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder setOptions(MethodOptions methodOptions) {
                copyOnWrite();
                MethodDescriptorProto methodDescriptorProto = (MethodDescriptorProto) this.instance;
                int i = MethodDescriptorProto.NAME_FIELD_NUMBER;
                methodDescriptorProto.x(methodOptions);
                return this;
            }
        }

        public static Builder newBuilder(MethodDescriptorProto methodDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(methodDescriptorProto);
        }

        public static MethodDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MethodDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static MethodDescriptorProto parseFrom(ByteString byteString) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static MethodDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static MethodDescriptorProto parseFrom(byte[] bArr) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static MethodDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static MethodDescriptorProto parseFrom(InputStream inputStream) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MethodDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MethodDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static MethodDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class MethodOptions extends GeneratedMessageLite.ExtendableMessage<MethodOptions, Builder> implements MethodOptionsOrBuilder {
        private static final MethodOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 33;
        public static final int FEATURES_FIELD_NUMBER = 35;
        public static final int IDEMPOTENCY_LEVEL_FIELD_NUMBER = 34;
        private static volatile Parser<MethodOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private boolean deprecated_;
        private FeatureSet features_;
        private int idempotencyLevel_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            MethodOptions methodOptions = new MethodOptions();
            DEFAULT_INSTANCE = methodOptions;
            GeneratedMessageLite.registerDefaultInstance(MethodOptions.class, methodOptions);
        }

        private MethodOptions() {
        }

        public static MethodOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static MethodOptions parseDelimitedFrom(InputStream inputStream) {
            return (MethodOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MethodOptions parseFrom(ByteBuffer byteBuffer) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<MethodOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        public final void A(IdempotencyLevel idempotencyLevel) {
            this.idempotencyLevel_ = idempotencyLevel.getNumber();
            this.bitField0_ |= 2;
        }

        public final void B(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            v();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new MethodOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0004\u0000\u0001!ϧ\u0004\u0000\u0001\u0002!ဇ\u0000\"᠌\u0001#ᐉ\u0002ϧЛ", new Object[]{"bitField0_", "deprecated_", "idempotencyLevel_", IdempotencyLevel.internalGetVerifier(), "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<MethodOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (MethodOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public IdempotencyLevel getIdempotencyLevel() {
            IdempotencyLevel idempotencyLevelForNumber = IdempotencyLevel.forNumber(this.idempotencyLevel_);
            return idempotencyLevelForNumber == null ? IdempotencyLevel.IDEMPOTENCY_UNKNOWN : idempotencyLevelForNumber;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 4) != 0;
        }

        public boolean hasIdempotencyLevel() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void o(Iterable iterable) {
            v();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            v();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            v();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.bitField0_ &= -2;
            this.deprecated_ = false;
        }

        public final void s() {
            this.features_ = null;
            this.bitField0_ &= -5;
        }

        public final void t() {
            this.bitField0_ &= -3;
            this.idempotencyLevel_ = 0;
        }

        public final void u() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void v() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void w(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 4;
        }

        public final void x(int i) {
            v();
            this.uninterpretedOption_.remove(i);
        }

        public final void y(boolean z) {
            this.bitField0_ |= 1;
            this.deprecated_ = z;
        }

        public final void z(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 4;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<MethodOptions, Builder> implements MethodOptionsOrBuilder {
            private Builder() {
                super(MethodOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.r();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.s();
                return this;
            }

            public Builder clearIdempotencyLevel() {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.t();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.u();
                return this;
            }

            public boolean getDeprecated() {
                return ((MethodOptions) this.instance).getDeprecated();
            }

            public FeatureSet getFeatures() {
                return ((MethodOptions) this.instance).getFeatures();
            }

            public IdempotencyLevel getIdempotencyLevel() {
                return ((MethodOptions) this.instance).getIdempotencyLevel();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((MethodOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((MethodOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((MethodOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasDeprecated() {
                return ((MethodOptions) this.instance).hasDeprecated();
            }

            public boolean hasFeatures() {
                return ((MethodOptions) this.instance).hasFeatures();
            }

            public boolean hasIdempotencyLevel() {
                return ((MethodOptions) this.instance).hasIdempotencyLevel();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.w(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i2 = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.x(i);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.y(z);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.z(featureSet);
                return this;
            }

            public Builder setIdempotencyLevel(IdempotencyLevel idempotencyLevel) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.A(idempotencyLevel);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.B(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i2 = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.z(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i2 = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.B(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                int i = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                MethodOptions methodOptions = (MethodOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = MethodOptions.DEPRECATED_FIELD_NUMBER;
                methodOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public enum IdempotencyLevel implements Internal.EnumLite {
            IDEMPOTENCY_UNKNOWN(0),
            NO_SIDE_EFFECTS(1),
            IDEMPOTENT(2);

            public static final int IDEMPOTENCY_UNKNOWN_VALUE = 0;
            public static final int IDEMPOTENT_VALUE = 2;
            public static final int NO_SIDE_EFFECTS_VALUE = 1;
            public static final h1 b = new h1();
            public final byte a;

            /* JADX WARN: Multi-variable type inference failed */
            IdempotencyLevel(int i) {
                this.a = i;
            }

            public static IdempotencyLevel forNumber(int i) {
                if (i == 0) {
                    return IDEMPOTENCY_UNKNOWN;
                }
                if (i == 1) {
                    return NO_SIDE_EFFECTS;
                }
                if (i != 2) {
                    return null;
                }
                return IDEMPOTENT;
            }

            public static Internal.EnumLiteMap<IdempotencyLevel> internalGetValueMap() {
                return b;
            }

            public static Internal.EnumVerifier internalGetVerifier() {
                return i1.a;
            }

            @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
            public final int getNumber() {
                return this.a;
            }

            @Deprecated
            public static IdempotencyLevel valueOf(int i) {
                return forNumber(i);
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(MethodOptions methodOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(methodOptions);
        }

        public static MethodOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MethodOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static MethodOptions parseFrom(ByteString byteString) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static MethodOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static MethodOptions parseFrom(byte[] bArr) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static MethodOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static MethodOptions parseFrom(InputStream inputStream) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static MethodOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static MethodOptions parseFrom(CodedInputStream codedInputStream) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static MethodOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (MethodOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class OneofDescriptorProto extends GeneratedMessageLite<OneofDescriptorProto, Builder> implements OneofDescriptorProtoOrBuilder {
        private static final OneofDescriptorProto DEFAULT_INSTANCE;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int OPTIONS_FIELD_NUMBER = 2;
        private static volatile Parser<OneofDescriptorProto> PARSER;
        private int bitField0_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private OneofOptions options_;

        static {
            OneofDescriptorProto oneofDescriptorProto = new OneofDescriptorProto();
            DEFAULT_INSTANCE = oneofDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(OneofDescriptorProto.class, oneofDescriptorProto);
        }

        private OneofDescriptorProto() {
        }

        public static OneofDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static OneofDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static OneofDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<OneofDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new OneofDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0001\u0001ဈ\u0000\u0002ᐉ\u0001", new Object[]{"bitField0_", "name_", "options_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<OneofDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (OneofDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public OneofOptions getOptions() {
            OneofOptions oneofOptions = this.options_;
            return oneofOptions == null ? OneofOptions.getDefaultInstance() : oneofOptions;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void l() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void m() {
            this.options_ = null;
            this.bitField0_ &= -3;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void n(OneofOptions oneofOptions) {
            oneofOptions.getClass();
            OneofOptions oneofOptions2 = this.options_;
            if (oneofOptions2 == null || oneofOptions2 == OneofOptions.getDefaultInstance()) {
                this.options_ = oneofOptions;
            } else {
                this.options_ = ((OneofOptions.Builder) OneofOptions.newBuilder(this.options_).mergeFrom(oneofOptions)).buildPartial();
            }
            this.bitField0_ |= 2;
        }

        public final void o(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void p(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void q(OneofOptions oneofOptions) {
            oneofOptions.getClass();
            this.options_ = oneofOptions;
            this.bitField0_ |= 2;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<OneofDescriptorProto, Builder> implements OneofDescriptorProtoOrBuilder {
            private Builder() {
                super(OneofDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder clearName() {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.l();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.m();
                return this;
            }

            public String getName() {
                return ((OneofDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((OneofDescriptorProto) this.instance).getNameBytes();
            }

            public OneofOptions getOptions() {
                return ((OneofDescriptorProto) this.instance).getOptions();
            }

            public boolean hasName() {
                return ((OneofDescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((OneofDescriptorProto) this.instance).hasOptions();
            }

            public Builder mergeOptions(OneofOptions oneofOptions) {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.n(oneofOptions);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.o(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.p(byteString);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(OneofOptions.Builder builder) {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                OneofOptions oneofOptions = (OneofOptions) builder.build();
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.q(oneofOptions);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder setOptions(OneofOptions oneofOptions) {
                copyOnWrite();
                OneofDescriptorProto oneofDescriptorProto = (OneofDescriptorProto) this.instance;
                int i = OneofDescriptorProto.NAME_FIELD_NUMBER;
                oneofDescriptorProto.q(oneofOptions);
                return this;
            }
        }

        public static Builder newBuilder(OneofDescriptorProto oneofDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(oneofDescriptorProto);
        }

        public static OneofDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static OneofDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static OneofDescriptorProto parseFrom(ByteString byteString) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static OneofDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static OneofDescriptorProto parseFrom(byte[] bArr) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static OneofDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static OneofDescriptorProto parseFrom(InputStream inputStream) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static OneofDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static OneofDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static OneofDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class OneofOptions extends GeneratedMessageLite.ExtendableMessage<OneofOptions, Builder> implements OneofOptionsOrBuilder {
        private static final OneofOptions DEFAULT_INSTANCE;
        public static final int FEATURES_FIELD_NUMBER = 1;
        private static volatile Parser<OneofOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private FeatureSet features_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            OneofOptions oneofOptions = new OneofOptions();
            DEFAULT_INSTANCE = oneofOptions;
            GeneratedMessageLite.registerDefaultInstance(OneofOptions.class, oneofOptions);
        }

        private OneofOptions() {
        }

        public static OneofOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static OneofOptions parseDelimitedFrom(InputStream inputStream) {
            return (OneofOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static OneofOptions parseFrom(ByteBuffer byteBuffer) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<OneofOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new OneofOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0002\u0000\u0001\u0001ϧ\u0002\u0000\u0001\u0002\u0001ᐉ\u0000ϧЛ", new Object[]{"bitField0_", "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<OneofOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (OneofOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 1) != 0;
        }

        public final void o(Iterable iterable) {
            t();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            t();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            t();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.features_ = null;
            this.bitField0_ &= -2;
        }

        public final void s() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void t() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void u(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 1;
        }

        public final void v(int i) {
            t();
            this.uninterpretedOption_.remove(i);
        }

        public final void w(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 1;
        }

        public final void x(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            t();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<OneofOptions, Builder> implements OneofOptionsOrBuilder {
            private Builder() {
                super(OneofOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.r();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.s();
                return this;
            }

            public FeatureSet getFeatures() {
                return ((OneofOptions) this.instance).getFeatures();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((OneofOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((OneofOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((OneofOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasFeatures() {
                return ((OneofOptions) this.instance).hasFeatures();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.u(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i2 = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.v(i);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.w(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.x(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i2 = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.w(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i2 = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.x(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                int i = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                OneofOptions oneofOptions = (OneofOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = OneofOptions.FEATURES_FIELD_NUMBER;
                oneofOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(OneofOptions oneofOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(oneofOptions);
        }

        public static OneofOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static OneofOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static OneofOptions parseFrom(ByteString byteString) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static OneofOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static OneofOptions parseFrom(byte[] bArr) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static OneofOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static OneofOptions parseFrom(InputStream inputStream) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static OneofOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static OneofOptions parseFrom(CodedInputStream codedInputStream) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static OneofOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (OneofOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ServiceDescriptorProto extends GeneratedMessageLite<ServiceDescriptorProto, Builder> implements ServiceDescriptorProtoOrBuilder {
        private static final ServiceDescriptorProto DEFAULT_INSTANCE;
        public static final int METHOD_FIELD_NUMBER = 2;
        public static final int NAME_FIELD_NUMBER = 1;
        public static final int OPTIONS_FIELD_NUMBER = 3;
        private static volatile Parser<ServiceDescriptorProto> PARSER;
        private int bitField0_;
        private ServiceOptions options_;
        private byte memoizedIsInitialized = 2;
        private String name_ = "";
        private Internal.ProtobufList<MethodDescriptorProto> method_ = GeneratedMessageLite.emptyProtobufList();

        static {
            ServiceDescriptorProto serviceDescriptorProto = new ServiceDescriptorProto();
            DEFAULT_INSTANCE = serviceDescriptorProto;
            GeneratedMessageLite.registerDefaultInstance(ServiceDescriptorProto.class, serviceDescriptorProto);
        }

        private ServiceDescriptorProto() {
        }

        public static ServiceDescriptorProto getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        public static Builder newBuilder() {
            return DEFAULT_INSTANCE.createBuilder();
        }

        public static ServiceDescriptorProto parseDelimitedFrom(InputStream inputStream) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ServiceDescriptorProto parseFrom(ByteBuffer byteBuffer) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<ServiceDescriptorProto> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new ServiceDescriptorProto();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0001\u0002\u0001ဈ\u0000\u0002Л\u0003ᐉ\u0001", new Object[]{"bitField0_", "name_", "method_", MethodDescriptorProto.class, "options_"});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<ServiceDescriptorProto> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (ServiceDescriptorProto.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public MethodDescriptorProto getMethod(int i) {
            return this.method_.get(i);
        }

        public int getMethodCount() {
            return this.method_.size();
        }

        public List<MethodDescriptorProto> getMethodList() {
            return this.method_;
        }

        public MethodDescriptorProtoOrBuilder getMethodOrBuilder(int i) {
            return this.method_.get(i);
        }

        public List<? extends MethodDescriptorProtoOrBuilder> getMethodOrBuilderList() {
            return this.method_;
        }

        public String getName() {
            return this.name_;
        }

        public ByteString getNameBytes() {
            return ByteString.copyFromUtf8(this.name_);
        }

        public ServiceOptions getOptions() {
            ServiceOptions serviceOptions = this.options_;
            return serviceOptions == null ? ServiceOptions.getDefaultInstance() : serviceOptions;
        }

        public boolean hasName() {
            return (this.bitField0_ & 1) != 0;
        }

        public boolean hasOptions() {
            return (this.bitField0_ & 2) != 0;
        }

        public final void l(Iterable iterable) {
            r();
            AbstractMessageLite.addAll(iterable, this.method_);
        }

        public final void m(int i, MethodDescriptorProto methodDescriptorProto) {
            methodDescriptorProto.getClass();
            r();
            this.method_.add(i, methodDescriptorProto);
        }

        public final void n(MethodDescriptorProto methodDescriptorProto) {
            methodDescriptorProto.getClass();
            r();
            this.method_.add(methodDescriptorProto);
        }

        public final void o() {
            this.method_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void p() {
            this.bitField0_ &= -2;
            this.name_ = getDefaultInstance().getName();
        }

        public final void q() {
            this.options_ = null;
            this.bitField0_ &= -3;
        }

        public final void r() {
            Internal.ProtobufList<MethodDescriptorProto> protobufList = this.method_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.method_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void s(ServiceOptions serviceOptions) {
            serviceOptions.getClass();
            ServiceOptions serviceOptions2 = this.options_;
            if (serviceOptions2 == null || serviceOptions2 == ServiceOptions.getDefaultInstance()) {
                this.options_ = serviceOptions;
            } else {
                this.options_ = ((ServiceOptions.Builder) ServiceOptions.newBuilder(this.options_).mergeFrom(serviceOptions)).buildPartial();
            }
            this.bitField0_ |= 2;
        }

        public final void t(int i) {
            r();
            this.method_.remove(i);
        }

        public final void u(int i, MethodDescriptorProto methodDescriptorProto) {
            methodDescriptorProto.getClass();
            r();
            this.method_.set(i, methodDescriptorProto);
        }

        public final void v(String str) {
            str.getClass();
            this.bitField0_ |= 1;
            this.name_ = str;
        }

        public final void w(ByteString byteString) {
            this.name_ = byteString.toStringUtf8();
            this.bitField0_ |= 1;
        }

        public final void x(ServiceOptions serviceOptions) {
            serviceOptions.getClass();
            this.options_ = serviceOptions;
            this.bitField0_ |= 2;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.Builder<ServiceDescriptorProto, Builder> implements ServiceDescriptorProtoOrBuilder {
            private Builder() {
                super(ServiceDescriptorProto.DEFAULT_INSTANCE);
            }

            public Builder addAllMethod(Iterable<? extends MethodDescriptorProto> iterable) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.l(iterable);
                return this;
            }

            public Builder addMethod(MethodDescriptorProto.Builder builder) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                MethodDescriptorProto methodDescriptorProtoBuild = builder.build();
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.n(methodDescriptorProtoBuild);
                return this;
            }

            public Builder clearMethod() {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.o();
                return this;
            }

            public Builder clearName() {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.p();
                return this;
            }

            public Builder clearOptions() {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.q();
                return this;
            }

            public MethodDescriptorProto getMethod(int i) {
                return ((ServiceDescriptorProto) this.instance).getMethod(i);
            }

            public int getMethodCount() {
                return ((ServiceDescriptorProto) this.instance).getMethodCount();
            }

            public List<MethodDescriptorProto> getMethodList() {
                return Collections.unmodifiableList(((ServiceDescriptorProto) this.instance).getMethodList());
            }

            public String getName() {
                return ((ServiceDescriptorProto) this.instance).getName();
            }

            public ByteString getNameBytes() {
                return ((ServiceDescriptorProto) this.instance).getNameBytes();
            }

            public ServiceOptions getOptions() {
                return ((ServiceDescriptorProto) this.instance).getOptions();
            }

            public boolean hasName() {
                return ((ServiceDescriptorProto) this.instance).hasName();
            }

            public boolean hasOptions() {
                return ((ServiceDescriptorProto) this.instance).hasOptions();
            }

            public Builder mergeOptions(ServiceOptions serviceOptions) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.s(serviceOptions);
                return this;
            }

            public Builder removeMethod(int i) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i2 = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.t(i);
                return this;
            }

            public Builder setMethod(int i, MethodDescriptorProto.Builder builder) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                MethodDescriptorProto methodDescriptorProtoBuild = builder.build();
                int i2 = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.u(i, methodDescriptorProtoBuild);
                return this;
            }

            public Builder setName(String str) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.v(str);
                return this;
            }

            public Builder setNameBytes(ByteString byteString) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.w(byteString);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setOptions(ServiceOptions.Builder builder) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                ServiceOptions serviceOptions = (ServiceOptions) builder.build();
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.x(serviceOptions);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addMethod(int i, MethodDescriptorProto methodDescriptorProto) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i2 = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.m(i, methodDescriptorProto);
                return this;
            }

            public Builder setMethod(int i, MethodDescriptorProto methodDescriptorProto) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i2 = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.u(i, methodDescriptorProto);
                return this;
            }

            public Builder setOptions(ServiceOptions serviceOptions) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.x(serviceOptions);
                return this;
            }

            public Builder addMethod(MethodDescriptorProto methodDescriptorProto) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                int i = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.n(methodDescriptorProto);
                return this;
            }

            public Builder addMethod(int i, MethodDescriptorProto.Builder builder) {
                copyOnWrite();
                ServiceDescriptorProto serviceDescriptorProto = (ServiceDescriptorProto) this.instance;
                MethodDescriptorProto methodDescriptorProtoBuild = builder.build();
                int i2 = ServiceDescriptorProto.NAME_FIELD_NUMBER;
                serviceDescriptorProto.m(i, methodDescriptorProtoBuild);
                return this;
            }
        }

        public static Builder newBuilder(ServiceDescriptorProto serviceDescriptorProto) {
            return DEFAULT_INSTANCE.createBuilder(serviceDescriptorProto);
        }

        public static ServiceDescriptorProto parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ServiceDescriptorProto parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static ServiceDescriptorProto parseFrom(ByteString byteString) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static ServiceDescriptorProto parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static ServiceDescriptorProto parseFrom(byte[] bArr) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static ServiceDescriptorProto parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static ServiceDescriptorProto parseFrom(InputStream inputStream) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ServiceDescriptorProto parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ServiceDescriptorProto parseFrom(CodedInputStream codedInputStream) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static ServiceDescriptorProto parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceDescriptorProto) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ServiceOptions extends GeneratedMessageLite.ExtendableMessage<ServiceOptions, Builder> implements ServiceOptionsOrBuilder {
        private static final ServiceOptions DEFAULT_INSTANCE;
        public static final int DEPRECATED_FIELD_NUMBER = 33;
        public static final int FEATURES_FIELD_NUMBER = 34;
        private static volatile Parser<ServiceOptions> PARSER = null;
        public static final int UNINTERPRETED_OPTION_FIELD_NUMBER = 999;
        private int bitField0_;
        private boolean deprecated_;
        private FeatureSet features_;
        private byte memoizedIsInitialized = 2;
        private Internal.ProtobufList<UninterpretedOption> uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();

        static {
            ServiceOptions serviceOptions = new ServiceOptions();
            DEFAULT_INSTANCE = serviceOptions;
            GeneratedMessageLite.registerDefaultInstance(ServiceOptions.class, serviceOptions);
        }

        private ServiceOptions() {
        }

        public static ServiceOptions getDefaultInstance() {
            return DEFAULT_INSTANCE;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder() {
            return (Builder) DEFAULT_INSTANCE.createBuilder();
        }

        public static ServiceOptions parseDelimitedFrom(InputStream inputStream) {
            return (ServiceOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ServiceOptions parseFrom(ByteBuffer byteBuffer) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer);
        }

        public static Parser<ServiceOptions> parser() {
            return DEFAULT_INSTANCE.getParserForType();
        }

        @Override // com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite
        public final Object dynamicMethod(GeneratedMessageLite.MethodToInvoke methodToInvoke, Object obj, Object obj2) {
            Parser defaultInstanceBasedParser;
            int i = 0;
            switch (z.a[methodToInvoke.ordinal()]) {
                case 1:
                    return new ServiceOptions();
                case 2:
                    return new Builder(i);
                case 3:
                    return GeneratedMessageLite.newMessageInfo(DEFAULT_INSTANCE, "\u0001\u0003\u0000\u0001!ϧ\u0003\u0000\u0001\u0002!ဇ\u0001\"ᐉ\u0000ϧЛ", new Object[]{"bitField0_", "deprecated_", "features_", "uninterpretedOption_", UninterpretedOption.class});
                case 4:
                    return DEFAULT_INSTANCE;
                case 5:
                    Parser<ServiceOptions> parser = PARSER;
                    if (parser != null) {
                        return parser;
                    }
                    synchronized (ServiceOptions.class) {
                        try {
                            defaultInstanceBasedParser = PARSER;
                            if (defaultInstanceBasedParser == null) {
                                defaultInstanceBasedParser = new GeneratedMessageLite.DefaultInstanceBasedParser(DEFAULT_INSTANCE);
                                PARSER = defaultInstanceBasedParser;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return defaultInstanceBasedParser;
                case 6:
                    return Byte.valueOf(this.memoizedIsInitialized);
                case 7:
                    this.memoizedIsInitialized = (byte) (obj == null ? 0 : 1);
                    return null;
                default:
                    kq0.g();
                    return null;
            }
        }

        public boolean getDeprecated() {
            return this.deprecated_;
        }

        public FeatureSet getFeatures() {
            FeatureSet featureSet = this.features_;
            return featureSet == null ? FeatureSet.getDefaultInstance() : featureSet;
        }

        public UninterpretedOption getUninterpretedOption(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public int getUninterpretedOptionCount() {
            return this.uninterpretedOption_.size();
        }

        public List<UninterpretedOption> getUninterpretedOptionList() {
            return this.uninterpretedOption_;
        }

        public UninterpretedOptionOrBuilder getUninterpretedOptionOrBuilder(int i) {
            return this.uninterpretedOption_.get(i);
        }

        public List<? extends UninterpretedOptionOrBuilder> getUninterpretedOptionOrBuilderList() {
            return this.uninterpretedOption_;
        }

        public boolean hasDeprecated() {
            return (this.bitField0_ & 2) != 0;
        }

        public boolean hasFeatures() {
            return (this.bitField0_ & 1) != 0;
        }

        public final void o(Iterable iterable) {
            u();
            AbstractMessageLite.addAll(iterable, this.uninterpretedOption_);
        }

        public final void p(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            u();
            this.uninterpretedOption_.add(i, uninterpretedOption);
        }

        public final void q(UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            u();
            this.uninterpretedOption_.add(uninterpretedOption);
        }

        public final void r() {
            this.bitField0_ &= -3;
            this.deprecated_ = false;
        }

        public final void s() {
            this.features_ = null;
            this.bitField0_ &= -2;
        }

        public final void t() {
            this.uninterpretedOption_ = GeneratedMessageLite.emptyProtobufList();
        }

        public final void u() {
            Internal.ProtobufList<UninterpretedOption> protobufList = this.uninterpretedOption_;
            if (protobufList.isModifiable()) {
                return;
            }
            this.uninterpretedOption_ = GeneratedMessageLite.mutableCopy(protobufList);
        }

        /* JADX WARN: Multi-variable type inference failed */
        public final void v(FeatureSet featureSet) {
            featureSet.getClass();
            FeatureSet featureSet2 = this.features_;
            if (featureSet2 == null || featureSet2 == FeatureSet.getDefaultInstance()) {
                this.features_ = featureSet;
            } else {
                this.features_ = ((FeatureSet.Builder) FeatureSet.newBuilder(this.features_).mergeFrom(featureSet)).buildPartial();
            }
            this.bitField0_ |= 1;
        }

        public final void w(int i) {
            u();
            this.uninterpretedOption_.remove(i);
        }

        public final void x(boolean z) {
            this.bitField0_ |= 2;
            this.deprecated_ = z;
        }

        public final void y(FeatureSet featureSet) {
            featureSet.getClass();
            this.features_ = featureSet;
            this.bitField0_ |= 1;
        }

        public final void z(int i, UninterpretedOption uninterpretedOption) {
            uninterpretedOption.getClass();
            u();
            this.uninterpretedOption_.set(i, uninterpretedOption);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder extends GeneratedMessageLite.ExtendableBuilder<ServiceOptions, Builder> implements ServiceOptionsOrBuilder {
            private Builder() {
                super(ServiceOptions.DEFAULT_INSTANCE);
            }

            public Builder addAllUninterpretedOption(Iterable<? extends UninterpretedOption> iterable) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.o(iterable);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption.Builder builder) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.q(uninterpretedOptionBuild);
                return this;
            }

            public Builder clearDeprecated() {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.r();
                return this;
            }

            public Builder clearFeatures() {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.s();
                return this;
            }

            public Builder clearUninterpretedOption() {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.t();
                return this;
            }

            public boolean getDeprecated() {
                return ((ServiceOptions) this.instance).getDeprecated();
            }

            public FeatureSet getFeatures() {
                return ((ServiceOptions) this.instance).getFeatures();
            }

            public UninterpretedOption getUninterpretedOption(int i) {
                return ((ServiceOptions) this.instance).getUninterpretedOption(i);
            }

            public int getUninterpretedOptionCount() {
                return ((ServiceOptions) this.instance).getUninterpretedOptionCount();
            }

            public List<UninterpretedOption> getUninterpretedOptionList() {
                return Collections.unmodifiableList(((ServiceOptions) this.instance).getUninterpretedOptionList());
            }

            public boolean hasDeprecated() {
                return ((ServiceOptions) this.instance).hasDeprecated();
            }

            public boolean hasFeatures() {
                return ((ServiceOptions) this.instance).hasFeatures();
            }

            public Builder mergeFeatures(FeatureSet featureSet) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.v(featureSet);
                return this;
            }

            public Builder removeUninterpretedOption(int i) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i2 = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.w(i);
                return this;
            }

            public Builder setDeprecated(boolean z) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.x(z);
                return this;
            }

            /* JADX WARN: Multi-variable type inference failed */
            public Builder setFeatures(FeatureSet.Builder builder) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                FeatureSet featureSet = (FeatureSet) builder.build();
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.y(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.z(i, uninterpretedOptionBuild);
                return this;
            }

            public /* synthetic */ Builder(int i) {
                this();
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i2 = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.p(i, uninterpretedOption);
                return this;
            }

            public Builder setFeatures(FeatureSet featureSet) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.y(featureSet);
                return this;
            }

            public Builder setUninterpretedOption(int i, UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i2 = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.z(i, uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(UninterpretedOption uninterpretedOption) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                int i = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.q(uninterpretedOption);
                return this;
            }

            public Builder addUninterpretedOption(int i, UninterpretedOption.Builder builder) {
                copyOnWrite();
                ServiceOptions serviceOptions = (ServiceOptions) this.instance;
                UninterpretedOption uninterpretedOptionBuild = builder.build();
                int i2 = ServiceOptions.FEATURES_FIELD_NUMBER;
                serviceOptions.p(i, uninterpretedOptionBuild);
                return this;
            }
        }

        /* JADX WARN: Multi-variable type inference failed */
        public static Builder newBuilder(ServiceOptions serviceOptions) {
            return (Builder) DEFAULT_INSTANCE.createBuilder(serviceOptions);
        }

        public static ServiceOptions parseDelimitedFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseDelimitedFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ServiceOptions parseFrom(ByteBuffer byteBuffer, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteBuffer, extensionRegistryLite);
        }

        public static ServiceOptions parseFrom(ByteString byteString) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString);
        }

        public static ServiceOptions parseFrom(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, byteString, extensionRegistryLite);
        }

        public static ServiceOptions parseFrom(byte[] bArr) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr);
        }

        public static ServiceOptions parseFrom(byte[] bArr, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, bArr, extensionRegistryLite);
        }

        public static ServiceOptions parseFrom(InputStream inputStream) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream);
        }

        public static ServiceOptions parseFrom(InputStream inputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, inputStream, extensionRegistryLite);
        }

        public static ServiceOptions parseFrom(CodedInputStream codedInputStream) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream);
        }

        public static ServiceOptions parseFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
            return (ServiceOptions) GeneratedMessageLite.parseFrom(DEFAULT_INSTANCE, codedInputStream, extensionRegistryLite);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public enum Edition implements Internal.EnumLite {
        EDITION_UNKNOWN(0),
        EDITION_LEGACY(900),
        EDITION_PROTO2(EDITION_PROTO2_VALUE),
        EDITION_PROTO3(999),
        EDITION_2023(1000),
        EDITION_2024(1001),
        EDITION_1_TEST_ONLY(1),
        EDITION_2_TEST_ONLY(2),
        EDITION_99997_TEST_ONLY(EDITION_99997_TEST_ONLY_VALUE),
        EDITION_99998_TEST_ONLY(EDITION_99998_TEST_ONLY_VALUE),
        EDITION_99999_TEST_ONLY(EDITION_99999_TEST_ONLY_VALUE),
        EDITION_MAX(Integer.MAX_VALUE);

        public static final int EDITION_1_TEST_ONLY_VALUE = 1;
        public static final int EDITION_2023_VALUE = 1000;
        public static final int EDITION_2024_VALUE = 1001;
        public static final int EDITION_2_TEST_ONLY_VALUE = 2;
        public static final int EDITION_99997_TEST_ONLY_VALUE = 99997;
        public static final int EDITION_99998_TEST_ONLY_VALUE = 99998;
        public static final int EDITION_99999_TEST_ONLY_VALUE = 99999;
        public static final int EDITION_LEGACY_VALUE = 900;
        public static final int EDITION_MAX_VALUE = Integer.MAX_VALUE;
        public static final int EDITION_PROTO2_VALUE = 998;
        public static final int EDITION_PROTO3_VALUE = 999;
        public static final int EDITION_UNKNOWN_VALUE = 0;
        public static final a0 b = new a0();
        public final int a;

        Edition(int i) {
            this.a = i;
        }

        public static Edition forNumber(int i) {
            if (i == 0) {
                return EDITION_UNKNOWN;
            }
            if (i == 1) {
                return EDITION_1_TEST_ONLY;
            }
            if (i == 2) {
                return EDITION_2_TEST_ONLY;
            }
            if (i == 900) {
                return EDITION_LEGACY;
            }
            if (i == Integer.MAX_VALUE) {
                return EDITION_MAX;
            }
            switch (i) {
                case EDITION_PROTO2_VALUE:
                    return EDITION_PROTO2;
                case 999:
                    return EDITION_PROTO3;
                case 1000:
                    return EDITION_2023;
                case 1001:
                    return EDITION_2024;
                default:
                    switch (i) {
                        case EDITION_99997_TEST_ONLY_VALUE:
                            return EDITION_99997_TEST_ONLY;
                        case EDITION_99998_TEST_ONLY_VALUE:
                            return EDITION_99998_TEST_ONLY;
                        case EDITION_99999_TEST_ONLY_VALUE:
                            return EDITION_99999_TEST_ONLY;
                        default:
                            return null;
                    }
            }
        }

        public static Internal.EnumLiteMap<Edition> internalGetValueMap() {
            return b;
        }

        public static Internal.EnumVerifier internalGetVerifier() {
            return b0.a;
        }

        @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
        public final int getNumber() {
            return this.a;
        }

        @Deprecated
        public static Edition valueOf(int i) {
            return forNumber(i);
        }
    }

    public static void registerAllExtensions(ExtensionRegistryLite extensionRegistryLite) {
    }
}
