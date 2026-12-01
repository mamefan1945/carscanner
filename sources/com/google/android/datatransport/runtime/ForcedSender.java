package com.google.android.datatransport.runtime;

import com.google.android.datatransport.Priority;
import com.google.android.datatransport.Transport;
import com.google.android.datatransport.runtime.logging.Logging;
import defpackage.b52;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ForcedSender {
    private ForcedSender() {
    }

    public static void sendBlocking(Transport<?> transport, Priority priority) {
        if (!(transport instanceof b52)) {
            Logging.w("ForcedSender", "Expected instance of `TransportImpl`, got `%s`.", transport);
        } else {
            TransportRuntime.getInstance().getUploader().logAndUpdateState(((b52) transport).a.withPriority(priority), 1);
        }
    }
}
