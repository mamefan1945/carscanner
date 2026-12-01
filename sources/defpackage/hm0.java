package defpackage;

import com.google.crypto.tink.internal.InternalConfiguration;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.PrimitiveRegistry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hm0 extends InternalConfiguration {
    public final PrimitiveRegistry a;

    public hm0(PrimitiveRegistry primitiveRegistry) {
        this.a = primitiveRegistry;
    }

    @Override // com.google.crypto.tink.internal.InternalConfiguration
    public final Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, Class cls) {
        return this.a.wrap(keysetHandleInterface, monitoringAnnotations, cls);
    }
}
