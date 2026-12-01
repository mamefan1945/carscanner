package defpackage;

import androidx.room.InvalidationTracker;
import androidx.room.RoomDatabase;
import java.lang.reflect.InvocationTargetException;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class pm0 implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ InvalidationTracker b;

    public /* synthetic */ pm0(InvalidationTracker invalidationTracker, byte b) {
        this.a = b;
        this.b = invalidationTracker;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws IllegalAccessException, InvocationTargetException {
        byte b = this.a;
        InvalidationTracker invalidationTracker = this.b;
        switch (b) {
            case 0:
                ec ecVar = invalidationTracker.f;
                if (ecVar != null) {
                    ecVar.c();
                }
                return w82.INSTANCE;
            case 1:
                ec ecVar2 = invalidationTracker.f;
                if (ecVar2 != null) {
                    ecVar2.a();
                }
                return w82.INSTANCE;
            default:
                RoomDatabase roomDatabase = invalidationTracker.a;
                return Boolean.valueOf(!roomDatabase.inCompatibilityMode() || roomDatabase.a());
        }
    }
}
