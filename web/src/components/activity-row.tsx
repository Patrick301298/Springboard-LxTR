import { Avatar } from "@/components/avatar";
import { describeActivity } from "@/lib/describe-activity";
import type { Activity } from "@/types/activity";

// Giờ theo máy người xem. Hộp thoại chỉ render ở trình duyệt nên không lo lệch với HTML của server.
const timeFormat = new Intl.DateTimeFormat("vi", { dateStyle: "short", timeStyle: "short" });

export function ActivityRow({ activity }: { activity: Activity }) {
  return (
    <li className="flex gap-3">
      <Avatar userId={activity.actorId} name={activity.actorName} />
      <div className="min-w-0 text-sm wrap-anywhere">
        <p>
          <span className="font-semibold">{activity.actorName}</span> {describeActivity(activity)}
        </p>
        <time dateTime={activity.createdAt} className="text-muted">
          {timeFormat.format(new Date(activity.createdAt))}
        </time>
      </div>
    </li>
  );
}
