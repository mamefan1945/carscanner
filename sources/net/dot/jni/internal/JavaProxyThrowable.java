package net.dot.jni.internal;

import java.util.ArrayList;
import net.dot.jni.GCUserPeerable;
import net.dot.jni.ManagedPeer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
final class JavaProxyThrowable extends Error implements GCUserPeerable {
    ArrayList<Object> managedReferences;

    static {
        ManagedPeer.registerNativeMembers(JavaProxyThrowable.class, "");
    }

    public JavaProxyThrowable() {
        this.managedReferences = new ArrayList<>();
    }

    @Override // net.dot.jni.GCUserPeerable
    public void jiAddManagedReference(Object obj) {
        this.managedReferences.add(obj);
    }

    @Override // net.dot.jni.GCUserPeerable
    public void jiClearManagedReferences() {
        this.managedReferences.clear();
    }

    public JavaProxyThrowable(String str) {
        super(str);
        this.managedReferences = new ArrayList<>();
    }
}
