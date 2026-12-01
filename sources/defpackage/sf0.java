package defpackage;

import com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sf0 implements i01 {
    public static final sf0 b = new sf0(0);
    public final /* synthetic */ byte a;

    public /* synthetic */ sf0(byte b2) {
        this.a = b2;
    }

    @Override // defpackage.i01
    public final wi1 a(Class cls) {
        switch (this.a) {
            case 0:
                if (!GeneratedMessageLite.class.isAssignableFrom(cls)) {
                    jj1.h("Unsupported message type: ".concat(cls.getName()));
                    return null;
                }
                try {
                    GeneratedMessageLite defaultInstance = GeneratedMessageLite.getDefaultInstance(cls.asSubclass(GeneratedMessageLite.class));
                    defaultInstance.getClass();
                    return (wi1) defaultInstance.dynamicMethod(GeneratedMessageLite.MethodToInvoke.BUILD_MESSAGE_INFO);
                } catch (Exception e) {
                    oc1.g("Unable to get message info for ".concat(cls.getName()), e);
                    return null;
                }
            default:
                throw new IllegalStateException("This should never be called.");
        }
    }

    @Override // defpackage.i01
    public final boolean b(Class cls) {
        switch (this.a) {
            case 0:
                return GeneratedMessageLite.class.isAssignableFrom(cls);
            default:
                return false;
        }
    }
}
