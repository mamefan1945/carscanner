package com.google.android.datatransport.runtime;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.scheduling.DefaultScheduler_Factory;
import com.google.android.datatransport.runtime.scheduling.SchedulingModule_WorkSchedulerFactory;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.Uploader_Factory;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.WorkInitializer_Factory;
import com.google.android.datatransport.runtime.scheduling.persistence.EventStore;
import com.google.android.datatransport.runtime.scheduling.persistence.SchemaManager_Factory;
import javax.inject.Provider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends TransportRuntimeComponent {
    public Provider a;
    public Factory b;
    public Provider c;
    public SchemaManager_Factory d;
    public Provider e;
    public Provider f;
    public SchedulingModule_WorkSchedulerFactory g;
    public DefaultScheduler_Factory h;
    public Uploader_Factory i;
    public WorkInitializer_Factory j;
    public Provider k;

    @Override // com.google.android.datatransport.runtime.TransportRuntimeComponent
    public final EventStore a() {
        return (EventStore) this.f.get();
    }
}
