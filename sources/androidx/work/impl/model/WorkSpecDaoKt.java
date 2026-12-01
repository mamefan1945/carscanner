package androidx.work.impl.model;

import androidx.work.WorkInfo;
import defpackage.ah2;
import defpackage.at;
import defpackage.fh2;
import defpackage.ka0;
import defpackage.vo;
import java.util.List;
import java.util.UUID;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkSpecDaoKt {
    public static final Flow a(Flow flow, at atVar) {
        flow.getClass();
        return ka0.b(ah2.l(new fh2(flow, (byte) 0)), atVar);
    }

    public static final Flow<WorkInfo> getWorkStatusPojoFlowDataForIds(WorkSpecDao workSpecDao, UUID uuid) {
        workSpecDao.getClass();
        uuid.getClass();
        return ah2.l(new fh2(workSpecDao.getWorkStatusPojoFlowDataForIds(vo.h(String.valueOf(uuid))), (byte) 1));
    }

    public static final Flow<List<WorkInfo>> getWorkStatusPojoFlowForName(WorkSpecDao workSpecDao, at atVar, String str) {
        workSpecDao.getClass();
        atVar.getClass();
        str.getClass();
        return a(workSpecDao.getWorkStatusPojoFlowForName(str), atVar);
    }

    public static final Flow<List<WorkInfo>> getWorkStatusPojoFlowForTag(WorkSpecDao workSpecDao, at atVar, String str) {
        workSpecDao.getClass();
        atVar.getClass();
        str.getClass();
        return a(workSpecDao.getWorkStatusPojoFlowForTag(str), atVar);
    }
}
