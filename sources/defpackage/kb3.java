package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public enum kb3 {
    VOID(Void.class),
    INT(Integer.class),
    LONG(Long.class),
    FLOAT(Float.class),
    DOUBLE(Double.class),
    BOOLEAN(Boolean.class),
    STRING(String.class),
    BYTE_STRING(f83.class),
    ENUM(Integer.class),
    MESSAGE(Object.class);

    public final Class a;

    static {
        f83 f83Var = f83.zza;
    }

    kb3(Class cls) {
        this.a = cls;
    }
}
