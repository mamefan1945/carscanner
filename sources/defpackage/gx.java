package defpackage;

import android.content.ContentValues;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.util.Base64;
import android.util.Log;
import androidx.car.app.FailureResponse;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.serialization.Bundleable;
import androidx.car.app.utils.f;
import androidx.concurrent.futures.CallbackToFutureAdapter;
import androidx.work.DirectExecutor;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.runtime.EncodedPayload;
import com.google.android.datatransport.runtime.EventInternal;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.firebase.transport.ClientMetrics;
import com.google.android.datatransport.runtime.firebase.transport.GlobalMetrics;
import com.google.android.datatransport.runtime.firebase.transport.LogEventDropped;
import com.google.android.datatransport.runtime.firebase.transport.LogSourceMetrics;
import com.google.android.datatransport.runtime.firebase.transport.StorageMetrics;
import com.google.android.datatransport.runtime.firebase.transport.TimeWindow;
import com.google.android.datatransport.runtime.logging.Logging;
import com.google.android.datatransport.runtime.scheduling.DefaultScheduler;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.Uploader;
import com.google.android.datatransport.runtime.scheduling.persistence.EventStore;
import com.google.android.datatransport.runtime.scheduling.persistence.PersistedEvent;
import com.google.android.datatransport.runtime.scheduling.persistence.SQLiteEventStore;
import com.google.android.datatransport.runtime.synchronization.SynchronizationGuard;
import com.google.android.datatransport.runtime.util.PriorityMapping;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.logging.Logger;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gx implements SynchronizationGuard.CriticalSection, CallbackToFutureAdapter.Resolver, sk1, zn1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    public /* synthetic */ gx(Object obj, Object obj2, TransportContext transportContext, byte b) {
        this.a = b;
        this.b = obj;
        this.d = obj2;
        this.c = transportContext;
    }

    @Override // androidx.concurrent.futures.CallbackToFutureAdapter.Resolver
    public Object a(CallbackToFutureAdapter.Completer completer) {
        byte b = this.a;
        Object obj = this.d;
        Object obj2 = this.c;
        Object obj3 = this.b;
        switch (b) {
            case 2:
                CoroutineContext coroutineContext = (CoroutineContext) obj3;
                completer.addCancellationListener(new k2((fn0) coroutineContext.get(fn0.Key), (byte) 18), DirectExecutor.INSTANCE);
                return oh.a(pt.a(coroutineContext), null, (tt) obj2, new it0((Function2) obj, completer, null), 1);
            default:
                String str = (String) obj2;
                AtomicBoolean atomicBoolean = new AtomicBoolean(false);
                completer.addCancellationListener(new ft0(atomicBoolean, (byte) 0), DirectExecutor.INSTANCE);
                ((Executor) obj3).execute(new gt0(atomicBoolean, completer, (Function0) obj, (byte) 0));
                return str;
        }
    }

    /* JADX WARN: Code duplicated, block: B:12:0x003f A[PHI: r11
  0x003f: PHI (r11v13 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason) = 
  (r11v6 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
  (r11v7 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
  (r11v8 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
  (r11v9 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
  (r11v10 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
  (r11v11 com.google.android.datatransport.runtime.firebase.transport.LogEventDropped$Reason)
 binds: [B:11:0x003d, B:14:0x0047, B:17:0x0050, B:20:0x0059, B:23:0x0062, B:26:0x006b] A[DONT_GENERATE, DONT_INLINE]] */
    @Override // defpackage.zn1
    public Object apply(Object obj) {
        long jInsert;
        SQLiteEventStore sQLiteEventStore;
        byte b = this.a;
        int i = 2;
        int i2 = 1;
        int i3 = 0;
        Object obj2 = this.d;
        Object obj3 = this.c;
        Object obj4 = this.b;
        switch (b) {
            case 6:
                SQLiteEventStore sQLiteEventStore2 = (SQLiteEventStore) obj4;
                EventInternal eventInternal = (EventInternal) obj2;
                TransportContext transportContext = (TransportContext) obj3;
                SQLiteDatabase sQLiteDatabase = (SQLiteDatabase) obj;
                Encoding encoding = SQLiteEventStore.f;
                long jSimpleQueryForLong = sQLiteEventStore2.a().compileStatement("PRAGMA page_size").simpleQueryForLong() * sQLiteEventStore2.c();
                kd kdVar = (kd) sQLiteEventStore2.d;
                if (jSimpleQueryForLong >= kdVar.b) {
                    sQLiteEventStore2.recordLogEventDropped(1L, LogEventDropped.Reason.CACHE_FULL, eventInternal.getTransportName());
                    return -1L;
                }
                Long lI = SQLiteEventStore.i(sQLiteDatabase, transportContext);
                if (lI != null) {
                    jInsert = lI.longValue();
                } else {
                    ContentValues contentValues = new ContentValues();
                    contentValues.put("backend_name", transportContext.getBackendName());
                    contentValues.put("priority", Integer.valueOf(PriorityMapping.toInt(transportContext.getPriority())));
                    contentValues.put("next_request_ms", (Integer) 0);
                    if (transportContext.getExtras() != null) {
                        contentValues.put("extras", Base64.encodeToString(transportContext.getExtras(), 0));
                    }
                    jInsert = sQLiteDatabase.insert("transport_contexts", null, contentValues);
                }
                int i4 = kdVar.f;
                byte[] bytes = eventInternal.getEncodedPayload().getBytes();
                boolean z = bytes.length <= i4;
                ContentValues contentValues2 = new ContentValues();
                contentValues2.put("context_id", Long.valueOf(jInsert));
                contentValues2.put("transport_name", eventInternal.getTransportName());
                contentValues2.put("timestamp_ms", Long.valueOf(eventInternal.getEventMillis()));
                contentValues2.put("uptime_ms", Long.valueOf(eventInternal.getUptimeMillis()));
                contentValues2.put("payload_encoding", eventInternal.getEncodedPayload().getEncoding().getName());
                contentValues2.put("code", eventInternal.getCode());
                contentValues2.put("num_attempts", (Integer) 0);
                contentValues2.put("inline", Boolean.valueOf(z));
                contentValues2.put("payload", z ? bytes : new byte[0]);
                contentValues2.put("product_id", eventInternal.getProductId());
                contentValues2.put("pseudonymous_id", eventInternal.getPseudonymousId());
                contentValues2.put("experiment_ids_clear_blob", eventInternal.getExperimentIdsClear());
                contentValues2.put("experiment_ids_encrypted_blob", eventInternal.getExperimentIdsEncrypted());
                long jInsert2 = sQLiteDatabase.insert("events", null, contentValues2);
                if (!z) {
                    int iCeil = (int) Math.ceil(((double) bytes.length) / ((double) i4));
                    for (int i5 = 1; i5 <= iCeil; i5++) {
                        byte[] bArrCopyOfRange = Arrays.copyOfRange(bytes, (i5 - 1) * i4, Math.min(i5 * i4, bytes.length));
                        ContentValues contentValues3 = new ContentValues();
                        contentValues3.put("event_id", Long.valueOf(jInsert2));
                        contentValues3.put("sequence_num", Integer.valueOf(i5));
                        contentValues3.put("bytes", bArrCopyOfRange);
                        sQLiteDatabase.insert("event_payloads", null, contentValues3);
                    }
                }
                for (Map.Entry<String, String> entry : eventInternal.getMetadata().entrySet()) {
                    ContentValues contentValues4 = new ContentValues();
                    contentValues4.put("event_id", Long.valueOf(jInsert2));
                    contentValues4.put(AppMeasurementSdk.ConditionalUserProperty.NAME, entry.getKey());
                    contentValues4.put(AppMeasurementSdk.ConditionalUserProperty.VALUE, entry.getValue());
                    sQLiteDatabase.insert("event_metadata", null, contentValues4);
                }
                return Long.valueOf(jInsert2);
            case 7:
                SQLiteEventStore sQLiteEventStore3 = (SQLiteEventStore) obj4;
                ArrayList arrayList = (ArrayList) obj2;
                TransportContext transportContext2 = (TransportContext) obj3;
                Cursor cursor = (Cursor) obj;
                Encoding encoding2 = SQLiteEventStore.f;
                while (cursor.moveToNext()) {
                    long j = cursor.getLong(i3);
                    int i6 = cursor.getInt(7) != 0 ? i2 : i3;
                    EventInternal.Builder uptimeMillis = EventInternal.builder().setTransportName(cursor.getString(i2)).setEventMillis(cursor.getLong(i)).setUptimeMillis(cursor.getLong(3));
                    if (i6 != 0) {
                        String string = cursor.getString(4);
                        uptimeMillis.setEncodedPayload(new EncodedPayload(string == null ? SQLiteEventStore.f : Encoding.of(string), cursor.getBlob(5)));
                        sQLiteEventStore = sQLiteEventStore3;
                    } else {
                        String string2 = cursor.getString(4);
                        Encoding encodingOf = string2 == null ? SQLiteEventStore.f : Encoding.of(string2);
                        Cursor cursorQuery = sQLiteEventStore3.a().query("event_payloads", new String[]{"bytes"}, "event_id = ?", new String[]{String.valueOf(j)}, null, null, "sequence_num");
                        try {
                            Encoding encoding3 = SQLiteEventStore.f;
                            ArrayList arrayList2 = new ArrayList();
                            int length = i3;
                            while (cursorQuery.moveToNext()) {
                                byte[] blob = cursorQuery.getBlob(i3);
                                arrayList2.add(blob);
                                length += blob.length;
                            }
                            byte[] bArr = new byte[length];
                            int length2 = i3;
                            int i7 = length2;
                            while (i7 < arrayList2.size()) {
                                byte[] bArr2 = (byte[]) arrayList2.get(i7);
                                SQLiteEventStore sQLiteEventStore4 = sQLiteEventStore3;
                                int i8 = i7;
                                System.arraycopy(bArr2, 0, bArr, length2, bArr2.length);
                                length2 += bArr2.length;
                                i7 = i8 + 1;
                                sQLiteEventStore3 = sQLiteEventStore4;
                            }
                            sQLiteEventStore = sQLiteEventStore3;
                            cursorQuery.close();
                            uptimeMillis.setEncodedPayload(new EncodedPayload(encodingOf, bArr));
                        } catch (Throwable th) {
                            cursorQuery.close();
                            throw th;
                        }
                    }
                    if (!cursor.isNull(6)) {
                        uptimeMillis.setCode(Integer.valueOf(cursor.getInt(6)));
                    }
                    if (!cursor.isNull(8)) {
                        uptimeMillis.setProductId(Integer.valueOf(cursor.getInt(8)));
                    }
                    if (!cursor.isNull(9)) {
                        uptimeMillis.setPseudonymousId(cursor.getString(9));
                    }
                    if (!cursor.isNull(10)) {
                        uptimeMillis.setExperimentIdsClear(cursor.getBlob(10));
                    }
                    if (!cursor.isNull(11)) {
                        uptimeMillis.setExperimentIdsEncrypted(cursor.getBlob(11));
                    }
                    arrayList.add(PersistedEvent.create(j, transportContext2, uptimeMillis.build()));
                    i = 2;
                    i2 = 1;
                    sQLiteEventStore3 = sQLiteEventStore;
                    i3 = 0;
                }
                return null;
            default:
                SQLiteEventStore sQLiteEventStore5 = (SQLiteEventStore) obj4;
                HashMap map = (HashMap) obj3;
                ClientMetrics.Builder builder = (ClientMetrics.Builder) obj2;
                Cursor cursor2 = (Cursor) obj;
                Encoding encoding4 = SQLiteEventStore.f;
                while (cursor2.moveToNext()) {
                    String string3 = cursor2.getString(0);
                    int i9 = cursor2.getInt(1);
                    LogEventDropped.Reason reason = LogEventDropped.Reason.REASON_UNKNOWN;
                    if (i9 != reason.getNumber()) {
                        LogEventDropped.Reason reason2 = LogEventDropped.Reason.MESSAGE_TOO_OLD;
                        if (i9 == reason2.getNumber()) {
                            reason = reason2;
                        } else {
                            reason2 = LogEventDropped.Reason.CACHE_FULL;
                            if (i9 == reason2.getNumber()) {
                                reason = reason2;
                            } else {
                                reason2 = LogEventDropped.Reason.PAYLOAD_TOO_BIG;
                                if (i9 == reason2.getNumber()) {
                                    reason = reason2;
                                } else {
                                    reason2 = LogEventDropped.Reason.MAX_RETRIES_REACHED;
                                    if (i9 == reason2.getNumber()) {
                                        reason = reason2;
                                    } else {
                                        reason2 = LogEventDropped.Reason.INVALID_PAYLOD;
                                        if (i9 == reason2.getNumber()) {
                                            reason = reason2;
                                        } else {
                                            reason2 = LogEventDropped.Reason.SERVER_ERROR;
                                            if (i9 == reason2.getNumber()) {
                                                reason = reason2;
                                            } else {
                                                Logging.d("SQLiteEventStore", "%n is not valid. No matched LogEventDropped-Reason found. Treated it as REASON_UNKNOWN", Integer.valueOf(i9));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    long j2 = cursor2.getLong(2);
                    if (!map.containsKey(string3)) {
                        map.put(string3, new ArrayList());
                    }
                    ((List) map.get(string3)).add(LogEventDropped.newBuilder().setReason(reason).setEventsDroppedCount(j2).build());
                }
                for (Map.Entry entry2 : map.entrySet()) {
                    builder.addLogSourceMetrics(LogSourceMetrics.newBuilder().setLogSource((String) entry2.getKey()).setLogEventDroppedList((List) entry2.getValue()).build());
                }
                long time = sQLiteEventStore5.b.getTime();
                SQLiteDatabase sQLiteDatabaseA = sQLiteEventStore5.a();
                sQLiteDatabaseA.beginTransaction();
                try {
                    Cursor cursorRawQuery = sQLiteDatabaseA.rawQuery("SELECT last_metrics_upload_ms FROM global_log_event_state LIMIT 1", new String[0]);
                    try {
                        Encoding encoding5 = SQLiteEventStore.f;
                        cursorRawQuery.moveToNext();
                        TimeWindow timeWindowBuild = TimeWindow.newBuilder().setStartMs(cursorRawQuery.getLong(0)).setEndMs(time).build();
                        cursorRawQuery.close();
                        sQLiteDatabaseA.setTransactionSuccessful();
                        sQLiteDatabaseA.endTransaction();
                        return builder.setWindow(timeWindowBuild).setGlobalMetrics(GlobalMetrics.newBuilder().setStorageMetrics(StorageMetrics.newBuilder().setCurrentCacheSizeBytes(sQLiteEventStore5.a().compileStatement("PRAGMA page_size").simpleQueryForLong() * sQLiteEventStore5.c()).setMaxCacheSizeBytes(s60.a.b).build()).build()).setAppNamespace((String) sQLiteEventStore5.e.get()).build();
                    } catch (Throwable th2) {
                        cursorRawQuery.close();
                        throw th2;
                    }
                } catch (Throwable th3) {
                    sQLiteDatabaseA.endTransaction();
                    throw th3;
                }
        }
    }

    @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
    public Object b() {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.d;
        Object obj3 = this.b;
        switch (b) {
            case 0:
                DefaultScheduler defaultScheduler = (DefaultScheduler) obj3;
                TransportContext transportContext = (TransportContext) obj;
                Logger logger = DefaultScheduler.f;
                defaultScheduler.d.persist(transportContext, (EventInternal) obj2);
                defaultScheduler.a.schedule(transportContext, 1);
                break;
            default:
                Uploader uploader = (Uploader) obj3;
                EventStore eventStore = uploader.c;
                eventStore.recordFailure((ArrayList) obj2);
                eventStore.recordNextCallTime((TransportContext) obj, uploader.g.getTime());
                break;
        }
        return null;
    }

    @Override // defpackage.sk1
    public Object call() {
        Bundleable bundleableCreate;
        byte b = this.a;
        Object obj = this.d;
        Object obj2 = this.c;
        IOnDoneCallback iOnDoneCallback = (IOnDoneCallback) this.b;
        switch (b) {
            case 4:
                String str = (String) obj;
                if (obj2 == null) {
                    bundleableCreate = null;
                } else {
                    try {
                        bundleableCreate = Bundleable.create(obj2);
                    } catch (uh e) {
                        f.f(iOnDoneCallback, str, e);
                        return null;
                    }
                }
                iOnDoneCallback.onSuccess(bundleableCreate);
                break;
            default:
                String str2 = (String) obj;
                try {
                    iOnDoneCallback.onFailure(Bundleable.create(new FailureResponse((Exception) obj2)));
                } catch (uh e2) {
                    Log.e("CarApp.Dispatch", "Serialization failure in ".concat(str2), e2);
                }
                break;
        }
        return null;
    }

    public /* synthetic */ gx(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
    }
}
