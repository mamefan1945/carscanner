package net.dot.jni;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ManagedPeer {
    private ManagedPeer() {
    }

    public static native void construct(Object obj, String str, Object... objArr);

    public static native void registerNativeMembers(Class<?> cls, String str);
}
