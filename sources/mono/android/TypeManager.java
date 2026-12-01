package mono.android;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TypeManager {
    static {
        Runtime.register("Java.Interop.TypeManager+JavaTypeManager, Mono.Android", TypeManager.class, "n_activate:(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Object;[Ljava/lang/Object;)V:GetActivateHandler\n");
    }

    public static void Activate(String str, String str2, Object obj, Object[] objArr) {
        n_activate(str, str2, obj, objArr);
    }

    private static native void n_activate(String str, String str2, Object obj, Object[] objArr);
}
