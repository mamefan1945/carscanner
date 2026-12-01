package androidx.annotation;

import defpackage.g60;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Target({ElementType.METHOD})
@Retention(RetentionPolicy.SOURCE)
public @interface InspectableProperty {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Target({ElementType.TYPE, ElementType.ANNOTATION_TYPE})
    @Retention(RetentionPolicy.SOURCE)
    public @interface EnumEntry {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Target({ElementType.TYPE, ElementType.ANNOTATION_TYPE})
    @Retention(RetentionPolicy.SOURCE)
    public @interface FlagEntry {
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ValueType {
        public static final ValueType COLOR;
        public static final ValueType GRAVITY;
        public static final ValueType INFERRED;
        public static final ValueType INT_ENUM;
        public static final ValueType INT_FLAG;
        public static final ValueType NONE;
        public static final ValueType RESOURCE_ID;
        public static final /* synthetic */ ValueType[] a;
        public static final /* synthetic */ g60 b;

        static {
            ValueType valueType = new ValueType("NONE", 0);
            NONE = valueType;
            ValueType valueType2 = new ValueType("INFERRED", 1);
            INFERRED = valueType2;
            ValueType valueType3 = new ValueType("INT_ENUM", 2);
            INT_ENUM = valueType3;
            ValueType valueType4 = new ValueType("INT_FLAG", 3);
            INT_FLAG = valueType4;
            ValueType valueType5 = new ValueType("COLOR", 4);
            COLOR = valueType5;
            ValueType valueType6 = new ValueType("GRAVITY", 5);
            GRAVITY = valueType6;
            ValueType valueType7 = new ValueType("RESOURCE_ID", 6);
            RESOURCE_ID = valueType7;
            ValueType[] valueTypeArr = {valueType, valueType2, valueType3, valueType4, valueType5, valueType6, valueType7};
            a = valueTypeArr;
            b = new g60(valueTypeArr);
        }

        public static EnumEntries<ValueType> getEntries() {
            return b;
        }

        public static ValueType valueOf(String str) {
            return (ValueType) Enum.valueOf(ValueType.class, str);
        }

        public static ValueType[] values() {
            return (ValueType[]) a.clone();
        }
    }
}
