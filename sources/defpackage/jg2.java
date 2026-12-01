package defpackage;

import com.google.crypto.tink.shaded.protobuf.CodedInputStream;

/* JADX WARN: Enum visitor error
java.lang.NullPointerException: Cannot invoke "java.util.List.iterator()" because the return value of "jadx.core.dex.nodes.MethodNode.getBasicBlocks()" is null
	at jadx.core.dex.visitors.EnumVisitor.searchEnumSuperCtrInsn(EnumVisitor.java:495)
	at jadx.core.dex.visitors.EnumVisitor.createEnumFieldByConstructor(EnumVisitor.java:473)
	at jadx.core.dex.visitors.EnumVisitor.processEnumFieldByRegister(EnumVisitor.java:422)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromFilledArray(EnumVisitor.java:351)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromInsn(EnumVisitor.java:284)
	at jadx.core.dex.visitors.EnumVisitor.convertToEnum(EnumVisitor.java:153)
	at jadx.core.dex.visitors.EnumVisitor.visit(EnumVisitor.java:102)
 */
/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class jg2 {
    public static final jg2 LAZY;
    public static final jg2 LOOSE;
    public static final jg2 STRICT;
    public static final /* synthetic */ jg2[] a;

    static {
        jg2 jg2Var = new jg2() { // from class: gg2
        };
        LOOSE = jg2Var;
        jg2 jg2Var2 = new jg2() { // from class: hg2
            @Override // defpackage.jg2
            public final Object b(CodedInputStream codedInputStream) {
                return codedInputStream.readStringRequireUtf8();
            }
        };
        STRICT = jg2Var2;
        jg2 jg2Var3 = new jg2() { // from class: ig2
            @Override // defpackage.jg2
            public final Object b(CodedInputStream codedInputStream) {
                return codedInputStream.readBytes();
            }
        };
        LAZY = jg2Var3;
        a = new jg2[]{jg2Var, jg2Var2, jg2Var3};
    }

    public static jg2 valueOf(String str) {
        return (jg2) Enum.valueOf(jg2.class, str);
    }

    public static jg2[] values() {
        return (jg2[]) a.clone();
    }

    public Object b(CodedInputStream codedInputStream) {
        return codedInputStream.readString();
    }
}
