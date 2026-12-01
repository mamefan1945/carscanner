package kotlin.reflect;

import defpackage.g60;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public interface KParameter extends KAnnotatedElement {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Kind {
        public static final Kind CONTEXT;
        public static final Kind EXTENSION_RECEIVER;
        public static final Kind INSTANCE;
        public static final Kind VALUE;
        public static final /* synthetic */ Kind[] a;
        public static final /* synthetic */ g60 b;

        static {
            Kind kind = new Kind("INSTANCE", 0);
            INSTANCE = kind;
            Kind kind2 = new Kind("CONTEXT", 1);
            CONTEXT = kind2;
            Kind kind3 = new Kind("EXTENSION_RECEIVER", 2);
            EXTENSION_RECEIVER = kind3;
            Kind kind4 = new Kind("VALUE", 3);
            VALUE = kind4;
            Kind[] kindArr = {kind, kind2, kind3, kind4};
            a = kindArr;
            b = new g60(kindArr);
        }

        public static EnumEntries<Kind> getEntries() {
            return b;
        }

        public static Kind valueOf(String str) {
            return (Kind) Enum.valueOf(Kind.class, str);
        }

        public static Kind[] values() {
            return (Kind[]) a.clone();
        }
    }

    int getIndex();

    Kind getKind();

    String getName();

    KType getType();

    boolean isOptional();

    boolean isVararg();
}
