package defpackage;

import android.content.Context;
import androidx.work.Configuration;
import androidx.work.WorkerParameters;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.foreground.ForegroundProcessor;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vh2 {
    public final Configuration a;
    public final WorkManagerTaskExecutor b;
    public final ForegroundProcessor c;
    public final WorkDatabase d;
    public final WorkSpec e;
    public final ArrayList f;
    public final Context g;
    public WorkerParameters.RuntimeExtras h;

    public vh2(Context context, Configuration configuration, WorkManagerTaskExecutor workManagerTaskExecutor, ForegroundProcessor foregroundProcessor, WorkDatabase workDatabase, WorkSpec workSpec, ArrayList arrayList) {
        context.getClass();
        configuration.getClass();
        foregroundProcessor.getClass();
        workDatabase.getClass();
        this.a = configuration;
        this.b = workManagerTaskExecutor;
        this.c = foregroundProcessor;
        this.d = workDatabase;
        this.e = workSpec;
        this.f = arrayList;
        Context applicationContext = context.getApplicationContext();
        applicationContext.getClass();
        this.g = applicationContext;
        this.h = new WorkerParameters.RuntimeExtras();
    }
}
