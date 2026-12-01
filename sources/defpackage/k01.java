package defpackage;

import android.content.Context;
import com.google.android.datatransport.runtime.backends.BackendFactory;
import com.google.android.datatransport.runtime.backends.BackendRegistry;
import com.google.android.datatransport.runtime.backends.CreationContext;
import com.google.android.datatransport.runtime.backends.TransportBackend;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k01 implements BackendRegistry {
    public final g9 a;
    public final wt b;
    public final HashMap c;

    public k01(Context context, wt wtVar) {
        g9 g9Var = new g9(context);
        this.c = new HashMap();
        this.a = g9Var;
        this.b = wtVar;
    }

    @Override // com.google.android.datatransport.runtime.backends.BackendRegistry
    public final synchronized TransportBackend a(String str) {
        if (this.c.containsKey(str)) {
            return (TransportBackend) this.c.get(str);
        }
        BackendFactory backendFactoryS = this.a.s(str);
        if (backendFactoryS == null) {
            return null;
        }
        wt wtVar = this.b;
        TransportBackend transportBackendCreate = backendFactoryS.create(CreationContext.create(wtVar.a, wtVar.b, wtVar.c, str));
        this.c.put(str, transportBackendCreate);
        return transportBackendCreate;
    }
}
